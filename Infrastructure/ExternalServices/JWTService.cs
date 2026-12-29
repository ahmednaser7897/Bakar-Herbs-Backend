using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.DTOs.Accounts;
using Application.DTOs.Options;
using Application.InterfacesServices;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
//this tool create signinKey:
//https://8gwifi.org/jwsgen.jsp
namespace Infrastructure.ExternalServices;

public class JwtService(IOptions<JwtOptions> jwtOptions, UserManager<ApplicationUser> userManager) : IJwtService
{
    public const string SecurityStampClaim = "stamp";
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    // Every login gets its own refresh token, so logging out on one phone doesn't close the others
    public async Task<TokenResponseDto> GenerateJwtToken(ApplicationUser user)
    {
        return await GenerateJwtToken(user, await GenerateRefreshToken(user));
    }

    private async Task<TokenResponseDto> GenerateJwtToken(ApplicationUser user, RefreshToken refresh)
    {
        //Generate a Claims
        var climes = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Name ?? ""),
            // Changes with the password, so tokens made before the change are refused (see JWTExtentions)
            new(SecurityStampClaim, user.SecurityStamp ?? "")
        };
        //get user roles and add it to claims
        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            climes.Add(new Claim(ClaimTypes.Role, role));
        }
        //Generate Token id clime(Jti) that will be changed each login
        climes.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
        //Generate signing Credentials
        var signinKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var signingCredentials = new SigningCredentials(signinKey, SecurityAlgorithms.HmacSha256);
        //create the token
        var jwtSecurityToken = new JwtSecurityToken(
            //issuer: the server that create the token
            issuer: _jwtOptions.Issuer,
            //audience: the server that will accept the token
            audience: _jwtOptions.Audience,
            //claims: the claims that will be added to the token
            claims: climes,
            //expires: the expiration time of the token
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.LifeTime),
            //signingCredentials: the credentials that will be used to sign the token
            signingCredentials: signingCredentials
        );
        var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        // ExecuteUpdate writes this column only, so a login doesn't count as an edit of the user (UpdatedAt)
        var now = DateTimeOffset.UtcNow;
        await _userManager.Users.Where(x => x.Id == user.Id).ExecuteUpdateAsync(x => x.SetProperty(u => u.LastLoginAt, now));
        user.LastLoginAt = now;
        return new TokenResponseDto
        {
            Token = token,
            RefreshTokenExpiresOn = refresh.ExpiresAt,
            RefreshToken = refresh.Token,
        };
    }

    private async Task<RefreshToken> GenerateRefreshToken(ApplicationUser user)
    {
        user.RefreshTokens.RemoveAll(t => !t.IsActive);
        var randomNumber = new byte[32];
        using var generator = RandomNumberGenerator.Create();
        generator.GetBytes(randomNumber);
        var refreshToken = new RefreshToken
        {
            Token = Convert.ToBase64String(randomNumber),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenLifeTime),
        };
        user.RefreshTokens.Add(refreshToken);
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new BadRequestException("Failed");
        }
        return refreshToken;
    }
    public async Task<TokenResponseDto> ReFreshToken(string refreshToken)
    {
        var user = await _userManager.Users.Include(t => t.RefreshTokens)
        .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken)) ??
        throw new BadRequestException("Your session has ended. Log in again");
        var activeToken = user.RefreshTokens.Single(t => t.Token == refreshToken);
        if (!activeToken.IsActive || user.IsDeleted || !user.IsActive)
        {
            throw new BadRequestException("Your session has ended. Log in again");
        }
        //The same refresh token stays until it expires
        return await GenerateJwtToken(user, activeToken);
    }

    public async Task<bool> ReVokeToken(string refreshToken)
    {
        var user = await _userManager.Users.Include(t => t.RefreshTokens)
        .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken)) ??
        throw new BadRequestException("Your session has ended. Log in again");
        var activeToken = user.RefreshTokens.Single(t => t.Token == refreshToken);
        if (!activeToken.IsActive || user.IsDeleted)
        {
            throw new BadRequestException("Your session has ended. Log in again");
        }
        activeToken.RevokedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return true;
    }

    // Closes every session of the user
    public async Task ReVokeAll(ApplicationUser user)
    {
        foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
        {
            token.RevokedAt = DateTime.UtcNow;
        }
        await _userManager.UpdateAsync(user);
    }
}
