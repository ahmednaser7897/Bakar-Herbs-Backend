using Infrastructure.Seeders;
using Microsoft.Extensions.Options;
using Presentation.IServiceCollectionExtensions;
using Presentation.Middlewares;
using Serilog;

namespace Presentation;

public static class Program
{
    public static async Task Main(string[] args)
    {
        // ASP.NET looks for wwwroot only once, here at the start. Without it the uploaded images aren't served
        Directory.CreateDirectory(Path.Combine("wwwroot", MyAppConstants.UploadsFolder));
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddAppDependencyInjection(builder.Configuration, builder.Environment);
        builder.Host.AddSerilogConfiguration();

        var app = builder.Build();
        app.UseSerilogRequestLogging();
        using (var scope = app.Services.CreateScope())
        {
            await IdentityRolesSeeder.SeedIdentityRolesAsync(scope.ServiceProvider);
        }
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        #region Localization Middleware
        var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
        app.UseRequestLocalization(options!.Value);
        #endregion
        app.UseMiddleware<GlobalExceptionHandling>();
        app.UseRouting();
        app.UseCors(MyAppConstants.CorsAllowAllPolicy);
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
