using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace contacts.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;
    private readonly IDiagnosticContext _diagnosticContext;


    public ExceptionHandlingMiddleware(RequestDelegate next, ILoggerFactory loggerFactory, IDiagnosticContext diagnosticContext)
    {
        _next = next;
        _logger = loggerFactory.CreateLogger<ExceptionHandlingMiddleware>();
        _diagnosticContext = diagnosticContext;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            if (e.InnerException != null)
            {
                _logger.LogError("{ExceptionType} {ExceptionMessage}", 
                    e.InnerException.GetType().ToString(),
                    e.InnerException.Message);
            }
            else
            {
                _logger.LogError("{ExceptionType} {ExceptionMessage}",e.GetType().ToString(), e.Message);
            }

            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Error Occured");
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}