using Application.DTOs.ShopSettings;
using Application.UseCases.ShopSettings.Commands;
using Application.UseCases.ShopSettings.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShopSettingController(IMediator Mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await Mediator.Send(new GetShopSettingQuery()));
    }

    [HttpPut]
    [Authorize(Roles = UserRoles.Management)]
    public async Task<IActionResult> Put(ShopSettingDto dto)
    {
        return Ok(await Mediator.Send(new UpdateShopSettingCommand() { Dto = dto }));
    }
}
