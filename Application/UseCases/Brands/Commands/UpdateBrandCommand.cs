using Application.DTOs.Brands;
using Application.DTOs.Response;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Brands.Commands;

public class UpdateBrandCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateBrandDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateBrandCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateBrandCommandHandler> Logger) : IRequestHandler<UpdateBrandCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Brand), request.Id);
        var model = await UnitOfWork.GetRepository<Brand>().GetById(request.Id) ?? throw new NotFoundException(nameof(Brand), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Brand>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
