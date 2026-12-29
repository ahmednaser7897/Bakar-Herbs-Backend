using System.Security.Claims;
using Application.DTOs.UserAddresses;
using Application.UseCases.UserAddresses.Commands;
using Application.UseCases.UserAddresses.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

// Each user sees and changes only their own addresses
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserAddressController(IMediator Mediator) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await Mediator.Send(new GetUserAddressesQuery(UserId)));
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateUserAddressDto dto)
    {
        return Ok(await Mediator.Send(new CreateUserAddressCommand() { UserId = UserId, Dto = dto }));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateUserAddressDto dto)
    {
        return Ok(await Mediator.Send(new UpdateUserAddressCommand() { Id = id, UserId = UserId, Dto = dto }));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteUserAddressCommand() { Id = id, UserId = UserId }));
    }
}
