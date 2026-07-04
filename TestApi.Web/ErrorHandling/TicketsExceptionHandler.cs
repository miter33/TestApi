using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestApi.Web.Exceptions;

namespace TestApi.Web.ErrorHandling
{
    public class TicketsExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not TicketsApiException ticketsApiException)
            {
                return false;
            }

            var problemDetails = new ProblemDetails
            {
                Status = ticketsApiException.StatusCode,
                Title = ticketsApiException.Title,
                Detail = ticketsApiException.Message
            };

            httpContext.Response.StatusCode = problemDetails.Status.Value;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
