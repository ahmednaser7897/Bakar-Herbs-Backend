using System.Security.Claims;
using Application.DTOs.Accounts;
using Application.UseCases.Auth.Commands;
using Application.UseCases.Auth.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

// The admins of the shop
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Management)]
public class UserController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await Mediator.Send(new GetAllUsersQuery()));
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateUserDto dto)
    {
        return Ok(await Mediator.Send(new CreateUserCommand(dto)));
    }

    [HttpPut("{id}/active")]
    public async Task<IActionResult> PutActive(string id, [FromQuery] bool value)
    {
        return Ok(await Mediator.Send(new SetUserActiveCommand(id, value, User.FindFirstValue(ClaimTypes.NameIdentifier)!)));
    }
}
