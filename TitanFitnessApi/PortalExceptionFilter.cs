using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Services;

namespace TitanFitnessApi;

public sealed class PortalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var error = context.Exception switch
        {
            Access.MailUnavailableException => (503, "Verification email is unavailable. Check the mail configuration."),
            PortalException domain => (domain.Missing ? 404 : 409, domain.Message),
            DbUpdateConcurrencyException => (409, "This record changed. Refresh and try again."),
            DbUpdateException { InnerException: Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation } }
                => (409, "This record already exists. Refresh and check the details."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (409, "This record already exists. Refresh and check the details."),
            _ => (0, "")
        };
        if (error.Item1 == 0) return;
        context.Result = new ObjectResult(new ProblemDetails { Status = error.Item1, Detail = error.Item2 })
        {
            StatusCode = error.Item1
        };
        context.ExceptionHandled = true;
    }
}
