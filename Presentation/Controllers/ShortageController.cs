using Application.DTOs.Shortages;
using Application.UseCases.Shortages.Commands;
using Application.UseCases.Shortages.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShortageController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ShortageParams param)
    {
        return Ok(await Mediator.Send(new GetAllShortagesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetShortageByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateShortageDto dto)
    {
        return Ok(await Mediator.Send(new CreateShortageCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateShortageDto dto)
    {
        return Ok(await Mediator.Send(new UpdateShortageCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteShortageCommand() { Id = id }));
    }

    [HttpPut("{id}/resolved")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> PutResolved(int id, [FromQuery] bool value = true)
    {
        return Ok(await Mediator.Send(new ResolveShortageCommand() { Id = id, Resolved = value }));
    }
}
