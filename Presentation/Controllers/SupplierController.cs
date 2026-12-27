using Application.DTOs.Suppliers;
using Application.UseCases.Suppliers.Commands;
using Application.UseCases.Suppliers.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SupplierController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams param)
    {
        return Ok(await Mediator.Send(new GetAllSuppliersQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetSupplierByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateSupplierDto dto)
    {
        return Ok(await Mediator.Send(new CreateSupplierCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateSupplierDto dto)
    {
        return Ok(await Mediator.Send(new UpdateSupplierCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteSupplierCommand() { Id = id }));
    }
}
