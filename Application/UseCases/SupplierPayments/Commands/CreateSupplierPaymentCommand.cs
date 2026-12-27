using Application.DTOs.Response;
using Application.DTOs.SupplierPayments;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.SupplierPayments.Commands;

// Returns the new id
public class CreateSupplierPaymentCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateSupplierPaymentDto Dto { get; set; }
}

public class CreateSupplierPaymentCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateSupplierPaymentCommandHandler> Logger) : IRequestHandler<CreateSupplierPaymentCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateSupplierPaymentCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(SupplierPayment));
        await SupplierPaymentRules.Check(UnitOfWork, request.Dto);
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<SupplierPayment>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
