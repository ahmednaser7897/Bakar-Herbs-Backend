using Application.UseCases.Reports.Commands;
using Application.UseCases.Reports.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportController(IMediator Mediator) : ControllerBase
{
    [HttpGet("home")]
    public async Task<IActionResult> Home()
    {
        return Ok(await Mediator.Send(new GetHomeQuery()));
    }

    // Without dates: this month until today
    [HttpGet("summary")]
    public async Task<IActionResult> Summary([FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        return Ok(await Mediator.Send(new GetSummaryQuery(from, to)));
    }

    // One row for each day or month
    [HttpGet("periods")]
    public async Task<IActionResult> Periods([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] bool byMonth = false)
    {
        return Ok(await Mediator.Send(new GetPeriodsQuery(from, to, byMonth)));
    }

    [HttpGet("suppliers")]
    public async Task<IActionResult> Suppliers([FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        return Ok(await Mediator.Send(new GetSuppliersReportQuery(from, to)));
    }

    [HttpGet("workers")]
    public async Task<IActionResult> Workers([FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        return Ok(await Mediator.Send(new GetWorkersReportQuery(from, to)));
    }

    [HttpGet("expiring")]
    public async Task<IActionResult> Expiring()
    {
        return Ok(await Mediator.Send(new GetExpiringQuery()));
    }

    // Hides the alert of this line
    [HttpPut("expiring/{id}/handled")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> PutExpiryHandled(int id)
    {
        return Ok(await Mediator.Send(new HandleExpiryCommand() { Id = id }));
    }
}
