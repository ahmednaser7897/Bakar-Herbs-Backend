using System.Text.Json.Serialization;
using Application.DTOs.Options;
using Application.InterfacesServices;
using Application.Resources;
using Application.Services;
using Application.UseCases.Auth.Queries;
using Domain.Interfaces.UnitOfWork;
using Infrastructure.Contexts;
using Infrastructure.ExternalServices;
using Infrastructure.Interceptors;
using Infrastructure.Services;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Presentation.Filters;

namespace Presentation.IServiceCollectionExtensions;

public static class ServiceCollectionExtentions
{
    // The only registration method Program.cs calls. Each concern has its own Add... method.
    public static void AddAppDependencyInjection(this IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
    {
        services.AddAppConfigurations(configuration);
        services.AddAppControllers();
        services.AddSwaggerWithJWTAuth();
        services.AddAppDbContext(configuration);
        services.AddAppIdentity();
        services.AddAppCors();
        services.AddAppCustomServises();
        services.AddJWTAuthentication(configuration, env);
        services.AddCustomLocalization();
        services.AddRateLimiterWithFixedWindow();
    }

    private static void AddAppConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        // Options pattern: inject IOptions<T> where the values are needed
        services.Configure<JwtOptions>(configuration.GetSection(MyAppConstants.JwtConfigSectionName));
        services.Configure<OtpOptions>(configuration.GetSection(MyAppConstants.OtpConfigSectionName));
        services.Configure<OwnerOptions>(configuration.GetSection(MyAppConstants.OwnerConfigSectionName));
    }

    private static void AddAppControllers(this IServiceCollection services)
    {
        // Turn off the automatic 400 response and use ValidateModelAttribute instead,
        // so validation errors have the same shape as every other response.
        services.AddControllers(options =>
          {
              options.Filters.Add<ValidateModelAttribute>();
              options.Filters.Add<LocalizeMessageFilter>();
          })
          .ConfigureApiBehaviorOptions(options => options.SuppressModelStateInvalidFilter = true)
          // Enums travel as names ("Cash"), not as numbers
          .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
          // The ErrorMessage of the DTOs is a key in SharedResource
          .AddDataAnnotationsLocalization(options => options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
    }

    private static void AddAppDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AppInterceptor>();
        services.AddDbContext<AppDbContext>(
            (sp, options) => options.UseSqlServer(
                configuration.GetConnectionString(MyAppConstants.DefaultConnection),
                // One query for each included list. A single join of images x packs repeats every row many times
                sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .AddInterceptors(
                sp.GetRequiredService<AppInterceptor>()
            ));
    }

    private static void AddAppCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(MyAppConstants.CorsAllowAllPolicy, policy =>
            {
                policy.AllowAnyOrigin();
                policy.AllowAnyMethod();
                policy.AllowAnyHeader();
            });
        });
    }

    private static void AddAppCustomServises(this IServiceCollection services)
    {
        // Scoped: one object per request, shared by everything in that request
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerInvoiceService, CustomerInvoiceService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IOtpSender, WhatsAppOtpSender>();
        services.AddScoped<IUnitOfWork, BaseUnitOfWork>();
        // Finds every handler in the Application project
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LoginQuery).Assembly));
    }
}
