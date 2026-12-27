using Application.DTOs.Expenses;
using Application.UseCases.Expenses.Commands;
using Application.UseCases.Expenses.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpenseController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ExpenseParams param)
    {
        return Ok(await Mediator.Send(new GetAllExpensesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetExpenseByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateExpenseDto dto)
    {
        return Ok(await Mediator.Send(new CreateExpenseCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateExpenseDto dto)
    {
        return Ok(await Mediator.Send(new UpdateExpenseCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteExpenseCommand() { Id = id }));
    }
}
