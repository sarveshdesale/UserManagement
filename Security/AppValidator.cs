using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Globalization;
using System.Diagnostics;

namespace Backend.Security
{
    public static class AppValidator
    {
        // ================= CONFIG FLAGS =================
        // Automatic = IIS / Local Machine
        // Service   = Docker / Podman / Remote
        public enum SerialNumberGetter
        {
            Automatic,
            Service
        }

        // 🔴 CHANGE MODE HERE
        private static readonly SerialNumberGetter SerialGetterMode =
            SerialNumberGetter.Automatic;

        // =================================================

        private static readonly string ExpectedSerial =
            Environment.GetEnvironmentVariable("APP_SERIAL_NUMBER") ?? "SGH224TQ0L";

        private static readonly string ServiceIP =
            Environment.GetEnvironmentVariable("APP_SERVICE_IP") ?? "http://10.191.0.83";

        private static readonly DateTime ExpirationDate = ParseExpirationDate(
            Environment.GetEnvironmentVariable("APP_EXPIRATION_DATE"),
            new DateTime(2026, 12, 26)
        );

        // ================= ENTRY =================
        public static async Task<bool> ValidateAsync()
        {
            // 🔒 Uncomment when expiry enforcement is required
            if (!CheckExpiration()) return false;

            //if (!await ValidateSerialAsync())
            //    return false;

            return true;
        }

        // ================= SERIAL VALIDATION =================

        private static async Task<bool> ValidateSerialAsync()
        {
            string? serial = SerialGetterMode switch
            {
                SerialNumberGetter.Automatic => GetSerialAutomatically(),
                SerialNumberGetter.Service => await GetSerialFromServiceAsync(),
                _ => null
            };

            // 🔍 DEBUG OUTPUT
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== LICENSE DEBUG ==========");
            Console.WriteLine($"Extracted Serial : [{serial}]");
            Console.WriteLine($"Expected Serial  : [{ExpectedSerial}]");
            Console.WriteLine("===================================");
            Console.ResetColor();

            if (string.IsNullOrWhiteSpace(serial))
                return false;

            return string.Equals(
                serial.Trim(),
                ExpectedSerial.Trim(),
                StringComparison.OrdinalIgnoreCase
            );
        }

        // ================= AUTOMATIC MODE =================

        private static string? GetSerialAutomatically()
        {
            string? serial;

            // 1️⃣ WMIC BIOS (older Windows)
            serial = RunCmd("wmic bios get serialnumber");
            if (!string.IsNullOrWhiteSpace(serial))
                return serial;

            // 2️⃣ PowerShell BIOS Serial (modern Windows)
            serial = RunPowerShell(
                "Get-CimInstance Win32_BIOS | Select-Object -ExpandProperty SerialNumber"
            );
            if (!string.IsNullOrWhiteSpace(serial))
                return serial;

            // 3️⃣ PowerShell CPU Processor ID
            serial = RunPowerShell(
                "Get-CimInstance Win32_Processor | Select-Object -ExpandProperty ProcessorId"
            );
            if (!string.IsNullOrWhiteSpace(serial))
                return serial;

            // 4️⃣ Final fallback (weak but deterministic)
            return Environment.MachineName;
        }

        // ================= SERVICE MODE =================

        private static async Task<string?> GetSerialFromServiceAsync()
        {
            try
            {
                using var httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(15)
                };

                var response = await httpClient.GetStringAsync(
                    $"{ServiceIP}:6594/api/service"
                );

                return CleanSerial(response);
            }
            catch
            {
                return null;
            }
        }

        // ================= CMD HELPER =================

        private static string? RunCmd(string command)
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c {command}",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();
                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                return CleanSerial(output);
            }
            catch
            {
                return null;
            }
        }

        // ================= POWERSHELL HELPER =================

        private static string? RunPowerShell(string command)
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = $"-NoProfile -Command \"{command}\"",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();
                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                return CleanSerial(output);
            }
            catch
            {
                return null;
            }
        }

        // ================= HELPERS =================

        private static string CleanSerial(string serial)
        {
            return serial
                .Replace("SerialNumber", "", StringComparison.OrdinalIgnoreCase)
                .Replace("ProcessorId", "", StringComparison.OrdinalIgnoreCase)
                .Replace("Name", "", StringComparison.OrdinalIgnoreCase)
                .Replace("\r", "")
                .Replace("\n", "")
                .Trim();
        }

        private static bool CheckExpiration()
        {
            return DateTime.UtcNow <= ExpirationDate;
        }

        private static DateTime ParseExpirationDate(string? dateStr, DateTime defaultDate)
        {
            if (DateTime.TryParseExact(
                dateStr,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var result))
            {
                return result;
            }

            return defaultDate;
        }
    }
}
