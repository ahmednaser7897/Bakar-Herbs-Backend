using Application.DTOs.ExpenseTypes;
using Application.UseCases.ExpenseTypes.Commands;
using Application.UseCases.ExpenseTypes.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpenseTypeController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams param)
    {
        return Ok(await Mediator.Send(new GetAllExpenseTypesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetExpenseTypeByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateExpenseTypeDto dto)
    {
        return Ok(await Mediator.Send(new CreateExpenseTypeCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateExpenseTypeDto dto)
    {
        return Ok(await Mediator.Send(new UpdateExpenseTypeCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteExpenseTypeCommand() { Id = id }));
    }
}
