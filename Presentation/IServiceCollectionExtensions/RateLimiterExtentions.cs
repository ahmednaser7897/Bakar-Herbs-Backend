using System.Threading.RateLimiting;
using Application.DTOs.Response;
using Presentation.Middlewares;

namespace Presentation.IServiceCollectionExtensions;

public static class RateLimiterExtentions
{
    public static void AddRateLimiterWithFixedWindow(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter =
                PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var key = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst(
                            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                            ?? "unknown-user"
                        : context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown-ip";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        key,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 30, // the home and invoice screens call several endpoints together
                            Window = TimeSpan.FromSeconds(1),
                            AutoReplenishment = true,
                            QueueLimit = 0
                        });
                });
            // Login and codes: 10 tries a minute from one address, so passwords and codes can't be guessed
            options.AddPolicy(MyAppConstants.AuthRateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown-ip",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                await JsonSerializerResponse.Serialize(CustomResponses.RateLimiterResponse(), context.HttpContext, StatusCodes.Status429TooManyRequests);
            };
        });
    }
}
