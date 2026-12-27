using Application.DTOs.Options;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Seeders;

public static class IdentityRolesSeeder
{
    // Every step checks before it writes, so this is safe on each start
    // and a role added later to UserRoles.Roles is created too.
    public static async Task SeedIdentityRolesAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var owner = services.GetRequiredService<IOptions<OwnerOptions>>().Value;
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentityRolesSeeder));

        if (services.GetRequiredService<IOptions<OtpOptions>>().Value.UseFixedCode)
            logger.LogWarning("Otp:UseFixedCode is ON: anyone who knows an admin's phone can change the password. Turn it off before entering real shop data");

        // Disposing without a commit rolls everything back
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        // 1. Create roles if they don't exist
        foreach (var role in UserRoles.Roles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;
            EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(role)), $"create role '{role}'");
        }

        // 2. Create the owner if it is configured and there isn't one (the owner may have changed the phone since)
        if (string.IsNullOrWhiteSpace(owner.Phone) || string.IsNullOrWhiteSpace(owner.Password))
        {
            logger.LogWarning("OwnerAccount is not configured, so no owner was created");
        }
        else if ((await userManager.GetUsersInRoleAsync(UserRoles.Owner)).Count == 0)
        {
            var user = new ApplicationUser
            {
                Name = owner.Name ?? "Owner",
                UserName = owner.Phone,
                PhoneNumber = owner.Phone
            };
            EnsureSucceeded(await userManager.CreateAsync(user, owner.Password), "create owner");
            EnsureSucceeded(await userManager.AddToRoleAsync(user, UserRoles.Owner), "assign owner role");
        }

        // 3. Commit only after every operation succeeds
        await transaction.CommitAsync();
    }

    private static void EnsureSucceeded(IdentityResult result, string step)
    {
        if (result.Succeeded)
            return;
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        throw new BadRequestException($"Failed to {step}: {errors}");
    }
}
