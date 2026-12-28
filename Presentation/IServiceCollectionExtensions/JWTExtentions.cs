using Application.DTOs.Options;
using Application.DTOs.Response;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Presentation.Middlewares;
using System.Text;
using System.Security.Claims;
using Domain.Entities;
using Infrastructure.ExternalServices;
using Microsoft.AspNetCore.Identity;

/*
Add this to appsettings.Development.json or appsettings.Production.json if it doesn't exist 

"JwtConfig": {
    "key": "ThisIsASecretKeyForDevelopment123456789",
    "issuer": "http://localhost:5131",
    "audience": "http://localhost:5131",
    "LifeTime":30
}

*/
namespace Presentation.IServiceCollectionExtensions;

public static class JWTExtentions
{

    public static void AddJWTAuthentication(this IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
    {
        var jwtOptions = configuration.GetSection(MyAppConstants.JwtConfigSectionName).Get<JwtOptions>();
        // Stop at startup with a clear message, not with a 500 on every request
        if (string.IsNullOrWhiteSpace(jwtOptions?.Key) || jwtOptions.Key.Length < 32)
        {
            throw new InvalidOperationException("JwtConfig:Key is missing or shorter than 32 characters. Set it in user secrets or an environment variable.");
        }
        //for JWT Authentication 
        //This configuration is applied when the application starts and is used by the application to authenticate requests.
        services.AddAuthentication(
          options =>
          {
              //This is the default authentication scheme that will be used to authenticate requests.
              options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
              //This is the default challenge scheme that will be used to challenge requests.
              options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
              //This is the default scheme that will be used to authenticate requests.
              options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
          }
          ).AddJwtBearer(
              options =>
              {
                  //this option is used to save the token in the client side
                  options.SaveToken = true;
                  //this option is used to require the https metadata
                  options.RequireHttpsMetadata = !env.IsDevelopment();
                  //this option is used to validate the token
                  options.TokenValidationParameters =
                  new TokenValidationParameters
                  {
                      //this option is used to validate the issuer
                      ValidateIssuer = true,
                      //this option is used to set the issuer
                      ValidIssuer = jwtOptions.Issuer,
                      //this option is used to validate the audience
                      ValidateAudience = true,
                      //this option is used to set the audience
                      ValidAudience = jwtOptions.Audience,
                      //this option is used to validate the lifetime
                      ValidateLifetime = true,
                      //this option is used to set the lifetime
                      ClockSkew = TimeSpan.Zero,
                      //this option is used to validate the issuer signing key
                      ValidateIssuerSigningKey = true,
                      //this option is used to set the issuer signing key
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),

                  };
                  options.Events = new JwtBearerEvents
                  {
                      // A token lives an hour. This makes stopping an account or changing a password work at once.
                      OnTokenValidated = async context =>
                      {
                          var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
                          var user = await userManager.FindByIdAsync(context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");
                          if (user == null || user.IsDeleted || !user.IsActive || user.SecurityStamp != context.Principal!.FindFirstValue(JwtService.SecurityStampClaim))
                              context.Fail("The session was closed");
                      },
                      OnChallenge = async context =>
                      {
                          // Prevent the default empty 401 response.
                          context.HandleResponse();
                          await JsonSerializerResponse.Serialize(CustomResponses.UnauthorizedResponse(), context.HttpContext, StatusCodes.Status401Unauthorized);
                      },
                      OnForbidden = async context =>
                      {
                          await JsonSerializerResponse.Serialize(CustomResponses.ForbiddenResponse(), context.HttpContext, StatusCodes.Status403Forbidden);
                      }
                  };
              }
          );
    }
}
