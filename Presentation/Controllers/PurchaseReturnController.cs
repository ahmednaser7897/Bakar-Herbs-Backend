using Application.DTOs.PurchaseReturns;
using Application.UseCases.PurchaseReturns.Commands;
using Application.UseCases.PurchaseReturns.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseReturnController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PurchaseParams param)
    {
        return Ok(await Mediator.Send(new GetAllPurchaseReturnsQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetPurchaseReturnByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreatePurchaseReturnDto dto)
    {
        return Ok(await Mediator.Send(new CreatePurchaseReturnCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreatePurchaseReturnDto dto)
    {
        return Ok(await Mediator.Send(new UpdatePurchaseReturnCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeletePurchaseReturnCommand() { Id = id }));
    }
}
