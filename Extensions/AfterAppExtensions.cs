
using Backend.Services;
using Microsoft.AspNetCore.Builder;

namespace Backend.Extensions
{
    public static partial class AppExtensions
    {
        public static void RegisterAfterAppDependencies(this WebApplication app)
        {
            app.RegisterSwagger();         // Configure middleware for development

            app.UseHttpsRedirection();     // Redirect HTTP requests to HTTPS

            app.UseCors("AllowAll"); // Adding cors

            app.UseAuthentication();       // Add this to enable JWT authentication
            app.UseAuthorization();        // Enable authorization

            app.RegisterLoggerMiddleware(); // Middleware for logging all requests and responses

            app.MapControllers().AllowAnonymous();           // Map controller endpoints
        }

        private static void RegisterSwagger(this WebApplication app)
        {

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
        }
        private static void RegisterLoggerMiddleware(this WebApplication app)
        {
            app.Use(async (context, next) =>
            {
                var loggingService = context.RequestServices.GetService<LoggingService>();

                // Log incoming request
                loggingService?.LogRequest($"{context.Request.Method} {context.Request.Path}");

                await next.Invoke();  // Call the next middleware in the pipeline

                // Log outgoing response
                loggingService?.LogResponse($"Response Status: {context.Response.StatusCode}");
            });
        }
    }
}
