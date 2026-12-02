using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace contacts.Filters.ResourceFilters;

public class FeatureDisabledResourceFilter : IAsyncResourceFilter
{
    private readonly bool _isDisabled;
    private readonly ILogger<FeatureDisabledResourceFilter> _logger;
    
    public FeatureDisabledResourceFilter(bool IsDisabled, ILogger<FeatureDisabledResourceFilter> logger)
    {
        _isDisabled = IsDisabled;
        _logger = logger;
    }
    
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        _logger.LogInformation("{FilterName}.{MethodName} - before", nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));

        if (_isDisabled)
        {
            //context.Result = new NotFoundResult(); //404 - Not Found Error Message
            
            context.Result = new StatusCodeResult(501); //501 - Not Implemented
        }
        else
        {
            await next();
        }
         
        await next();

        _logger.LogInformation("{FilterName}.{MethodName} - after", nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));

    }
}