using Microsoft.Extensions.Primitives;
using System.Data;
using System.Reflection;

namespace Backend.Utils
{
    public class ConfigUtils
    {
        public static async Task<IResult> GetExcel1File(string filePath)
        {
            try
            {
                // Check if the file exists
                if (!File.Exists(filePath))
                {
                    return Results.NotFound("File not found.");
                }

                // Open the file and copy it to a memory stream
                var memoryStream = new MemoryStream();
                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    await fileStream.CopyToAsync(memoryStream);
                }

                // Reset the memory stream position to the beginning
                memoryStream.Position = 0;

                // Return the file as a downloadable Excel file
                string filename = GetImageNameFromPath(filePath);
                return Results.File(memoryStream,
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    filename);
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during file processing
                return Results.Problem(ex.Message);
            }
        }

        public static string GetImageNameFromPath(string path)
        {
            try
            {
                return path.Split(Path.DirectorySeparatorChar)[^1];
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public static object SetValuesFromFormData(IFormCollection fc, object obj)
        {
            IEnumerable<KeyValuePair<string, StringValues>> keyValuePairs = fc;
            Dictionary<string, StringValues> dictionary = keyValuePairs.ToDictionary(kv => kv.Key, kv => kv.Value);

            foreach (string key in dictionary.Keys)
            {
                PropertyInfo property = obj.GetType().GetProperty(key);
                if (property != null)
                {
                    if (obj.GetType().GetProperty(key) != null)
                    {
                        Type propertyType = obj.GetType().GetProperty(key).PropertyType;
                        string typestring = propertyType.GetTypeInfo().FullName;
                        object value = ConvertToType(dictionary[key], typestring);
                        property.SetValue(obj, value);
                    }
                }

            }
            return obj;
        }
        private static object ConvertToType(string value, string typestring)
        {
            if (value == "")
            {
                return null;
            }
            if (typestring.Contains("String"))
            {
                return value;
            }
            else if (typestring.Contains("System.Int64"))
            {
                long longvalue;
                if (long.TryParse(value, out longvalue))
                    return longvalue;
                else
                    throw new InvalidCastException($"Cannot convert value '{value}' to type '{typestring}'.");
            }
            else if (typestring.Contains("System.Int32"))
            {
                int intValue;
                if (int.TryParse(value, out intValue))
                    return intValue;
                else
                    throw new InvalidCastException($"Cannot convert value '{value}' to type '{typestring}'.");
            }
            else if (typestring.Contains("System.Decimal"))
            {
                decimal decimalValue;
                if (decimal.TryParse(value, out decimalValue))
                    return decimalValue;
                else
                    throw new InvalidCastException($"Cannot convert value '{value}' to type '{typestring}'.");
            }
            else if (typestring.Contains("System.Boolean"))
            {
                int intValue;
                if (int.TryParse(value, out intValue))
                {
                    if (intValue == 0)
                    {
                        return false;
                    }
                    return true;
                }
                else if (typestring.Contains("String"))
                {
                    if (value == "true" || value == "True" || value == "TRUE")
                    {
                        return true;
                    }
                    else if (value == "false" || value == "False" || value == "FALSE")
                    {
                        return false;
                    }
                    else
                        throw new InvalidCastException($"Cannot convert value '{value}' to type '{typestring}'.");
                }
                else
                    throw new InvalidCastException($"Cannot convert value '{value}' to type '{typestring}'.");
            }
            else
            {
                throw new InvalidCastException($"Conversion to type '{typestring}' is not supported.");
            }
        }

        public static async Task<DataTable> ListToDataTable<L>(List<L> input)
        {
            DataTable dataTable = new DataTable(typeof(L).Name);

            PropertyInfo[] Props = typeof(L).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in Props)
            {
                Type propType = prop.PropertyType;
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    propType = Nullable.GetUnderlyingType(propType);
                }

                dataTable.Columns.Add(prop.Name, propType);
            }

            foreach (L item in input)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
    }
}
