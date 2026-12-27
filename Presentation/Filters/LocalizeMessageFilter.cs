using Application.DTOs.Response;
using Application.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;

namespace Presentation.Filters;

// Handlers write the English message; here it becomes the language of the request.
// The English text is the key in SharedResource.
public class LocalizeMessageFilter(IStringLocalizer<SharedResource> localizer) : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult { Value: BaseApiResponse response } && !string.IsNullOrEmpty(response.Message))
            response.Message = localizer[response.Message];
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
