using Application.UseCases.Uploads.Commands;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Management)]
public class UploadController(IMediator Mediator) : ControllerBase
{
    // multipart/form-data with one field named "file"
    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Post(IFormFile? file)
    {
        if (file == null || file.Length == 0) throw new BadRequestException("Choose an image");
        await using var stream = file.OpenReadStream();
        return Ok(await Mediator.Send(new UploadImageCommand() { Content = stream }));
    }
}
