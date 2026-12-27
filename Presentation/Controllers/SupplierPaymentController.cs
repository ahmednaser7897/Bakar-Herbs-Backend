using Application.DTOs.SupplierPayments;
using Application.UseCases.SupplierPayments.Commands;
using Application.UseCases.SupplierPayments.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SupplierPaymentController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PurchaseParams param)
    {
        return Ok(await Mediator.Send(new GetAllSupplierPaymentsQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetSupplierPaymentByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateSupplierPaymentDto dto)
    {
        return Ok(await Mediator.Send(new CreateSupplierPaymentCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateSupplierPaymentDto dto)
    {
        return Ok(await Mediator.Send(new UpdateSupplierPaymentCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteSupplierPaymentCommand() { Id = id }));
    }
}
