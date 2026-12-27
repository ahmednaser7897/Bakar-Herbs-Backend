using Application.DTOs.Response;
using Application.DTOs.SupplierPayments;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.SupplierPayments.Commands;

public class UpdateSupplierPaymentCommand : IRequest<BaseApiResponse<bool>>
{
    public required CreateSupplierPaymentDto Dto { get; set; }
    public required int Id { get; set; }
}

public class UpdateSupplierPaymentCommandHandler(IUnitOfWork UnitOfWork, ILogger<UpdateSupplierPaymentCommandHandler> Logger) : IRequestHandler<UpdateSupplierPaymentCommand, BaseApiResponse<bool>>
{
    public async Task<BaseApiResponse<bool>> Handle(UpdateSupplierPaymentCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating {Entity} with Id {Id}", nameof(SupplierPayment), request.Id);
        var model = await UnitOfWork.GetRepository<SupplierPayment>().GetById(request.Id) ?? throw new NotFoundException(nameof(SupplierPayment), request.Id);
        request.Dto.Id = model.Id;
        await SupplierPaymentRules.Check(UnitOfWork, request.Dto);
        // Writes every column, so ToEntit() must set all of them
        await UnitOfWork.GetRepository<SupplierPayment>().Update(request.Dto.ToEntit());
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<bool>.Success(true, "Updated successfully") : BaseApiResponse<bool>.Fail("Failed");
    }
}
