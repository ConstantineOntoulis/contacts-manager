using Microsoft.AspNetCore.Mvc.Filters;

namespace contacts.Filters.ResultFilters;

public class PersonAlwaysRunResultFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        throw new NotImplementedException();
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        if (context.Filters.OfType<SkipFilter>().Any())
        {
            return;
        }
    }
}