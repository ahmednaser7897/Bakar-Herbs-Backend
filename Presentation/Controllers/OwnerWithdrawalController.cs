using Application.DTOs.OwnerWithdrawals;
using Application.UseCases.OwnerWithdrawals.Commands;
using Application.UseCases.OwnerWithdrawals.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OwnerWithdrawalController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateRangeParams param)
    {
        return Ok(await Mediator.Send(new GetAllOwnerWithdrawalsQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetOwnerWithdrawalByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateOwnerWithdrawalDto dto)
    {
        return Ok(await Mediator.Send(new CreateOwnerWithdrawalCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateOwnerWithdrawalDto dto)
    {
        return Ok(await Mediator.Send(new UpdateOwnerWithdrawalCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteOwnerWithdrawalCommand() { Id = id }));
    }
}
