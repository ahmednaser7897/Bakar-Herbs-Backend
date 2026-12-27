using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Uploads.Commands;

// Returns the path to save in the product, invoice or profile
public class UploadImageCommand : IRequest<BaseApiResponse<string>>
{
    public required Stream Content { get; set; }
}

public class UploadImageCommandHandler(IFileService FileService, ILogger<UploadImageCommandHandler> Logger) : IRequestHandler<UploadImageCommand, BaseApiResponse<string>>
{
    public async Task<BaseApiResponse<string>> Handle(UploadImageCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Uploading an image");
        return BaseApiResponse<string>.Success(await FileService.SaveImage(request.Content, cancellationToken), "Saved successfully");
    }
}
