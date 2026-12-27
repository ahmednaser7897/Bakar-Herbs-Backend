using System.Text.Json;

namespace Presentation.Middlewares;

public class JsonSerializerResponse
{
    public static async Task Serialize(object response, HttpContext context, int statusCode = StatusCodes.Status200OK)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        var json = JsonSerializer.Serialize(response, JsonOptions);
        await context.Response.WriteAsync(json);
    }
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
}
