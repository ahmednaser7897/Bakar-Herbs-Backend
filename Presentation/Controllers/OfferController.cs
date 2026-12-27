using Application.DTOs.Offers;
using Application.UseCases.Offers.Commands;
using Application.UseCases.Offers.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OfferController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] OfferParams param)
    {
        return Ok(await Mediator.Send(new GetAllOffersQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetOfferByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateOfferDto dto)
    {
        return Ok(await Mediator.Send(new CreateOfferCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateOfferDto dto)
    {
        return Ok(await Mediator.Send(new UpdateOfferCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteOfferCommand() { Id = id }));
    }

    [HttpPut("{id}/active")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> PutActive(int id, [FromQuery] bool value)
    {
        return Ok(await Mediator.Send(new SetOfferActiveCommand() { Id = id, IsActive = value }));
    }
}
