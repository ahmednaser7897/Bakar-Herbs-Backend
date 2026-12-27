using Application.DTOs.Response;
using Application.DTOs.Suppliers;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Suppliers.Commands;

public class UpdateSupplierCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateSupplierDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateSupplierCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateSupplierCommandHandler> Logger) : IRequestHandler<UpdateSupplierCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(Supplier), request.Id);
        var model = await UnitOfWork.GetRepository<Supplier>().GetById(request.Id) ?? throw new NotFoundException(nameof(Supplier), request.Id);
        request.Dto.Id = model.Id;
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<Supplier>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
