using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace OpenAPI.Exceptions
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
         : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.StatusCode = exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                BusinessRuleException br => br.StatusCode,
                _ => StatusCodes.Status500InternalServerError
            };


            // Use the built-in ProblemDetailsService to generate a standardized
            // RFC 9457 compliant error response.
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                // Attach the current HttpContext
                HttpContext = httpContext,

                // Pass the thrown exception to the formatter
                Exception = exception,

                // Provide a custom ProblemDetails object
                ProblemDetails = new()
                {
                    // Type typically identifies the kind of problem or category
                    Type = exception.GetType().Name,

                    // Human-readable summary of the problem
                    Title = "Error Has Occurred",

                    // More specific details (but safe to expose)
                    Detail = exception.Message
                }
            });
        }
    }
}
