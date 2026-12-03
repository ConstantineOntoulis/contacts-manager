using Microsoft.AspNetCore.Mvc.Filters;

namespace contacts.Filters.ActionFilters;

public class FactoryResponseHeaderActionFilterAttribute(string key, string value, int order) : Attribute, IFilterFactory, IOrderedFilter
{
    public bool IsReusable => false;
    public int Order { get; } = order;

    public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<FactoryResponseHeaderActionFilter>>();

        return new FactoryResponseHeaderActionFilter(logger, key, value);
    }
}

public class FactoryResponseHeaderActionFilter(ILogger<FactoryResponseHeaderActionFilter> logger, string key, string value) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        logger.LogInformation("{FilterName}.{MethodName}", nameof(FactoryResponseHeaderActionFilter), nameof(OnActionExecuting));
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        logger.LogInformation("{FilterName}.{MethodName}", nameof(FactoryResponseHeaderActionFilter), nameof(OnActionExecuted));
        context.HttpContext.Response.Headers[key] = value;
    }
}