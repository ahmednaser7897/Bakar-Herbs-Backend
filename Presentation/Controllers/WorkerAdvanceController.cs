using Application.DTOs.WorkerAdvances;
using Application.UseCases.WorkerAdvances.Commands;
using Application.UseCases.WorkerAdvances.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkerAdvanceController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ExpenseParams param)
    {
        return Ok(await Mediator.Send(new GetAllWorkerAdvancesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetWorkerAdvanceByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateWorkerAdvanceDto dto)
    {
        return Ok(await Mediator.Send(new CreateWorkerAdvanceCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateWorkerAdvanceDto dto)
    {
        return Ok(await Mediator.Send(new UpdateWorkerAdvanceCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteWorkerAdvanceCommand() { Id = id }));
    }
}
