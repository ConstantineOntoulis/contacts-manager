using Microsoft.AspNetCore.Mvc.Filters;

namespace contacts.Filters.ActionFilters;

public class ResponseHeaderActionFilter : ActionFilterAttribute
{
    //private readonly ILogger<ResponseHeaderActionFilter> _logger;
    private readonly string _key;
    private readonly string _value;

    public ResponseHeaderActionFilter(/*ILogger<ResponseHeaderActionFilter> logger,*/ string key, string value)
    {
        //_logger = logger;
        _key = key;
        _value = value;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {

    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        context.HttpContext.Response.Headers[_key] = _value;
    }
}