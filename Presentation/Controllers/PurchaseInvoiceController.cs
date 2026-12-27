using Application.DTOs.PurchaseInvoices;
using Application.UseCases.PurchaseInvoices.Commands;
using Application.UseCases.PurchaseInvoices.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseInvoiceController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PurchaseParams param)
    {
        return Ok(await Mediator.Send(new GetAllPurchaseInvoicesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetPurchaseInvoiceByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreatePurchaseInvoiceDto dto)
    {
        return Ok(await Mediator.Send(new CreatePurchaseInvoiceCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreatePurchaseInvoiceDto dto)
    {
        return Ok(await Mediator.Send(new UpdatePurchaseInvoiceCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeletePurchaseInvoiceCommand() { Id = id }));
    }
}
