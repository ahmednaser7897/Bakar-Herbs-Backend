using Application.DTOs.DailySales;
using Application.UseCases.DailySales.Commands;
using Application.UseCases.DailySales.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DailySaleController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateRangeParams param)
    {
        return Ok(await Mediator.Send(new GetAllDailySalesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetDailySaleByIdQuery(id)));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteDailySaleCommand() { Id = id }));
    }

    // One row per day: a day that exists is replaced
    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateDailySaleDto dto)
    {
        return Ok(await Mediator.Send(new SaveDailySaleCommand() { Dto = dto }));
    }
}
