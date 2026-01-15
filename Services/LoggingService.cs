namespace Backend.Services
{
    public class LoggingService
    {
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            _logger = logger;
        }

        public void LogRequest(string message)
        {
            _logger.LogInformation("[REQUEST] {Message}", message);
        }

        public void LogResponse(string message)
        {
            _logger.LogInformation("[RESPONSE] {Message}", message);
        }
    }
}
