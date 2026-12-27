using Application.DTOs.Products;
using Application.UseCases.Products.Commands;
using Application.UseCases.Products.Queries;
using Domain.Enums;
using Domain.Specification.Params;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ProductParams param)
    {
        return Ok(await Mediator.Send(new GetAllProductsQuery(param)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await Mediator.Send(new GetProductByIdQuery(id)));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Post(CreateProductDto dto)
    {
        return Ok(await Mediator.Send(new CreateProductCommand() { Dto = dto }));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] CreateProductDto dto)
    {
        return Ok(await Mediator.Send(new UpdateProductCommand() { Dto = dto, Id = id }));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Remove(int id)
    {
        return Ok(await Mediator.Send(new DeleteProductCommand() { Id = id }));
    }

    // How the purchase cost changed, newest first
    [HttpGet("{id}/priceHistory")]
    public async Task<IActionResult> GetPriceHistory(int id)
    {
        return Ok(await Mediator.Send(new GetPriceHistoryQuery(id)));
    }

    [HttpPut("{id}/active")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> PutActive(int id, [FromQuery] bool value)
    {
        return Ok(await Mediator.Send(new PatchProductCommand() { Id = id, IsActive = value }));
    }

    // The prices are fine even though the cost went up
    [HttpPut("{id}/priceReviewed")]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> PutPriceReviewed(int id)
    {
        return Ok(await Mediator.Send(new PatchProductCommand() { Id = id, PriceReviewNeeded = false }));
    }
}
