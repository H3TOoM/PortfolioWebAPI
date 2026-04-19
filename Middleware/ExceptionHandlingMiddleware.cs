using System.Net;
using System.Text.Json;
using PortfolioWebAPI.Exceptions;

namespace PortfolioWebAPI.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches all unhandled exceptions
    /// and returns a consistent API response format
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {ExceptionMessage}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new ExceptionResponse();

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = new ExceptionResponse
                    {
                        Success = false,
                        Message = notFoundEx.Message,
                        StatusCode = (int)HttpStatusCode.NotFound
                    };
                    break;

                case ValidationException validationEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new ExceptionResponse
                    {
                        Success = false,
                        Message = validationEx.Message,
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        Errors = validationEx.Errors.Any() ? validationEx.Errors : null
                    };
                    break;

                case ArgumentException argEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new ExceptionResponse
                    {
                        Success = false,
                        Message = argEx.Message,
                        StatusCode = (int)HttpStatusCode.BadRequest
                    };
                    break;

                default:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = new ExceptionResponse
                    {
                        Success = false,
                        Message = "An unexpected error occurred. Please try again later.",
                        StatusCode = (int)HttpStatusCode.InternalServerError
                    };
                    break;
            }

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);

            return context.Response.WriteAsync(json);
        }
    }

    /// <summary>
    /// Response model for exception handling
    /// </summary>
    internal class ExceptionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}