using Application.DTOs.Brands;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Brands.Commands;

// Returns the new id
public class CreateBrandCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateBrandDto Dto { get; set; }
}

public class CreateBrandCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateBrandCommandHandler> Logger) : IRequestHandler<CreateBrandCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Brand));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Brand>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
