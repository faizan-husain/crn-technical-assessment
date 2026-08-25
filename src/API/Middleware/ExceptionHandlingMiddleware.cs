using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductsApi.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductsApi.API.Middleware
{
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
                _logger.LogError(ex, "An unhandled exception occurred during request execution. TraceIdentifier: {TraceIdentifier}", context.TraceIdentifier);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            context.Response.ContentType = "application/json";

            var statusCode = StatusCodes.Status500InternalServerError;
            var message = "An internal server error occurred.";
            IDictionary<string, string[]> errors = new Dictionary<string, string[]>();

            if (exception is NotFoundException notFoundException)
            {
                statusCode = StatusCodes.Status404NotFound;
                message = notFoundException.Message;
            }
            else if (exception is ValidationAppException validationException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                message = validationException.Message;
                errors = validationException.Errors;
            }

            context.Response.StatusCode = statusCode;

            var response = new
            {
                traceId,
                statusCode,
                message,
                errors = errors.Count > 0 ? errors : null
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}
