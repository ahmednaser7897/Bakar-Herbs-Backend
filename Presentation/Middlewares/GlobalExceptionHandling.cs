using Application.DTOs.Response;
using Application.Resources;
using Domain.Exceptions;
using Microsoft.Extensions.Localization;

namespace Presentation.Middlewares;

public class GlobalExceptionHandling(RequestDelegate next, ILogger<GlobalExceptionHandling> logger, IHostEnvironment env, IStringLocalizer<SharedResource> localizer)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionHandling> _logger = logger;
    private readonly IHostEnvironment _env = env;
    private readonly IStringLocalizer<SharedResource> _localizer = localizer;


    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
            // Check for 404 Not Found after the next middleware has processed the request
            // because some endpoints may not throw exceptions but still result in a 404 response.
            // so 404 is not handled by the exception handling middleware, but we can check the response status code after the next middleware has processed the request.
            if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted)
            {
                throw new NotFoundException(resourceName: "Endpoint", id: context.Request.Path);
            }
        }
        // Once the response has started, the status and body can no longer be replaced
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // A broken business rule is normal, so it isn't an error in the log
        if (ex is CustomException) _logger.LogWarning("{Exception}: {Message}", ex.GetType().Name, ex.Message);
        else _logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        int CustomResponseStatusCode = context.Response.StatusCode;

        if (ex is CustomException customException)
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            CustomResponseStatusCode = customException.StatusCode;
        }

        // Only our own exceptions carry a message meant for the user. "X with id 5 was not found" stays in the log.
        string message = _localizer[ex switch
        {
            NotFoundException => NotFoundException.CustomMessage,
            CustomException => ex.Message,
            _ => _env.IsDevelopment() ? ex.Message : InternalServerErrorException.CustomMessage,
        }];

        object response = _env.IsDevelopment()
        ?
        new DevelopmentExceptionResponse
        {
            StatusCode = CustomResponseStatusCode,
            Message = message,
            Status = false,
            StackTrace = ex.StackTrace,
            InnerException = ex.InnerException?.Message,
            InnerStackTrace = ex.InnerException?.StackTrace,
            Path = context.Request.Path,
        }

        : new ProductionExceptionResponse
        {
            StatusCode = CustomResponseStatusCode,
            Message = message,
            Status = false,
            Path = context.Request.Path,
        };
        await JsonSerializerResponse.Serialize(response, context, context.Response.StatusCode);
    }
}
