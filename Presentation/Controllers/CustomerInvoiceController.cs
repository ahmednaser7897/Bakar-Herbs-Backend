using Application.DTOs.CustomerInvoices;
using Application.UseCases.CustomerInvoices.Commands;
using Application.UseCases.CustomerInvoices.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerInvoiceController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateRangeParams param)
    {
        return Ok(await Mediator.Send(new GetAllCustomerInvoicesQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetCustomerInvoiceByIdQuery(id)));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteCustomerInvoiceCommand() { Id = id }));
    }

    // Prices the lines without saving
    [HttpPost("quote")]
    public async Task<IActionResult> Quote(CreateCustomerInvoiceDto dto)
    {
        return Ok(await Mediator.Send(new QuoteCustomerInvoiceQuery(dto)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateCustomerInvoiceDto dto)
    {
        return Ok(await Mediator.Send(new CreateCustomerInvoiceCommand() { Dto = dto }));
    }
}
