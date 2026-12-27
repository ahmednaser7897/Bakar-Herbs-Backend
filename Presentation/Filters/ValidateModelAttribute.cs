using Application.DTOs.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Filters;

public class ValidateModelAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(m => (m.Value?.Errors.Count ?? default) > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => (kvp.Value?.Errors ?? []).Select(e => e.ErrorMessage).AsEnumerable()
                );

            var errorResponse = new ValidationErrorResponse(errors);
            // Show the first rule that was broken. Keys such as "$.amount" are JSON errors written for developers
            var isJsonError = errors.Keys.Any(x => x.StartsWith('$'));
            var firstMessage = errors.Values.SelectMany(x => x).FirstOrDefault(x => !string.IsNullOrEmpty(x));
            if (!isJsonError && firstMessage != null) errorResponse.Message = firstMessage;
            context.Result = new OkObjectResult(errorResponse);
        }
    }
}
