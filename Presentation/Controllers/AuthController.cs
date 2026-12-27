using System.Security.Claims;
using Application.DTOs.Accounts;
using Application.UseCases.Auth.Commands;
using Application.UseCases.Auth.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator Mediator) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("login")]
    [EnableRateLimiting(MyAppConstants.AuthRateLimitPolicy)]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        return Ok(await Mediator.Send(new LoginQuery(dto)));
    }

    // Forgot password: ask for a code, check it, then send it again with the new password
    [HttpPost("forgotPassword")]
    [EnableRateLimiting(MyAppConstants.AuthRateLimitPolicy)]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        return Ok(await Mediator.Send(new ForgotPasswordCommand(dto)));
    }

    [HttpPost("verifyOtp")]
    [EnableRateLimiting(MyAppConstants.AuthRateLimitPolicy)]
    public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
    {
        return Ok(await Mediator.Send(new VerifyOtpCommand(dto)));
    }

    [HttpPost("resetPassword")]
    [EnableRateLimiting(MyAppConstants.AuthRateLimitPolicy)]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        return Ok(await Mediator.Send(new ResetPasswordCommand(dto)));
    }

    [HttpPost("reFreshToken")]
    public async Task<IActionResult> ReFreshToken([FromBody] ReCreateTokenRequestDto dto)
    {
        return Ok(await Mediator.Send(new ReFreshTokenCommand(dto.RefreshToken)));
    }

    // Log out
    [HttpPost("reVokeToken")]
    public async Task<IActionResult> RevokeToken([FromBody] ReCreateTokenRequestDto dto)
    {
        return Ok(await Mediator.Send(new ReVokeTokenCommand(dto.RefreshToken)));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        return Ok(await Mediator.Send(new GetUserQuery(UserId)));
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<IActionResult> PutMe(UpdateUserDto dto)
    {
        return Ok(await Mediator.Send(new UpdateUserCommand(UserId, dto)));
    }

    // Answers like login, because the old tokens stop working
    [HttpPost("changePassword")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        return Ok(await Mediator.Send(new ChangePasswordCommand(UserId, dto)));
    }
}
