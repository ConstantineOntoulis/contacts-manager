using Microsoft.AspNetCore.Mvc.Filters;

namespace contacts.Filters.ResultFilters;

public class PersonsListResultFilter(ILogger<PersonsListResultFilter> logger) : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        logger.LogInformation("{FilterName}.{MethodName} - before",
            nameof(PersonsListResultFilter),
            nameof(OnResultExecutionAsync));

        await next();
        
        logger.LogInformation("{FilterName}.{MethodName} - after",
            nameof(PersonsListResultFilter),
            nameof(OnResultExecutionAsync));
        
        context.HttpContext.Request.Headers["Last-Modified"] = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
    }
}