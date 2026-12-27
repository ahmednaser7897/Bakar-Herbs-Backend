using Application.DTOs.Brands;
using Application.UseCases.Brands.Commands;
using Application.UseCases.Brands.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BrandController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams param)
    {
        return Ok(await Mediator.Send(new GetAllBrandsQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetBrandByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateBrandDto dto)
    {
        return Ok(await Mediator.Send(new CreateBrandCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateBrandDto dto)
    {
        return Ok(await Mediator.Send(new UpdateBrandCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteBrandCommand() { Id = id }));
    }
}
