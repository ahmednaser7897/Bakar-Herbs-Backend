using Domain.Entities;
using Infrastructure.Authorization;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Identity;

namespace Presentation.IServiceCollectionExtensions;

public static class IdentityExtentions
{
    public static void AddAppIdentity(this IServiceCollection services)
    {
        //For Authentication
        services.AddIdentity<ApplicationUser, IdentityRole>(
        options =>
        {
            //options.Password
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;
            // 5 wrong passwords lock the account for 5 minutes
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.AllowedForNewUsers = true;
        }
        ).AddClaimsPrincipalFactory<AppUserClaimsPrincipalFactory>()
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();
    }
}
