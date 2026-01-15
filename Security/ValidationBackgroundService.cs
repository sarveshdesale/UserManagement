using Backend.Security;

namespace Backend.Security
{
    public class ValidationBackgroundService : BackgroundService
    {
        private readonly ILogger<ValidationBackgroundService> _logger;
        private readonly IHostApplicationLifetime _appLifetime;

        public ValidationBackgroundService(ILogger<ValidationBackgroundService> logger, IHostApplicationLifetime appLifetime)
        {
            _logger = logger;
            _appLifetime = appLifetime;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    bool valid = await AppValidator.ValidateAsync();
                    if (!valid)
                    {
                        _logger.LogError("App validation failed. Shutting down.");
                        // Trigger graceful shutdown
                        _appLifetime.StopApplication();
                        break;
                    }
                    else
                    {
                        _logger.LogInformation("App validation succeeded.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception during validation.");
                    // Optional: decide whether to shutdown or continue
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }

}
