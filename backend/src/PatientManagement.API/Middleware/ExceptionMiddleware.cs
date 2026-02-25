// ExceptionMiddleware.cs — Global exception handling middleware.
//
// WHAT'S MIDDLEWARE?
// Middleware is code that runs on EVERY request, sitting between the client
// and your controllers like a filter. Think of it like airport security:
// every passenger (request) goes through the same checkpoints (middleware)
// before reaching their gate (controller).
//
// This particular middleware catches ANY unhandled exception from your entire
// application and converts it into a clean JSON error response instead of
// returning an ugly HTML error page or a 500 with no information.

using System.Net;
using System.Text.Json;
using PatientManagement.Application.DTOs;

namespace PatientManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass the request to the next middleware/controller.
                // If nothing throws, we're done!
                await _next(context);
            }
            catch (Exception ex)
            {
                // Something went wrong. Log the full error for debugging,
                // but send a SAFE message to the client (never expose internal details).
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponse();

            // Map different exception types to appropriate HTTP status codes.
            switch (exception)
            {
                case ArgumentException:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message = exception.Message;
                    break;

                case UnauthorizedAccessException:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.Message = "You are not authorized to perform this action.";
                    break;

                case KeyNotFoundException:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Message = exception.Message;
                    break;

                default:
                    // For unexpected errors, NEVER send the actual error message to the client.
                    // It could contain sensitive information like connection strings or SQL queries.
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.Message = "An internal server error occurred. Please try again later.";
                    break;
            }

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
