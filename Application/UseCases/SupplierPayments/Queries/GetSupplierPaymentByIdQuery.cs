using Application.DTOs.Response;
using Application.DTOs.SupplierPayments;
using Application.InterfacesServices;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.SupplierPayments;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.SupplierPayments.Queries;

public class GetSupplierPaymentByIdQuery(int id) : IRequest<BaseApiResponse<SupplierPaymentDto>>
{
    public int Id { get; set; } = id;
}

public class GetSupplierPaymentByIdQueryHandler(IUnitOfWork UnitOfWork, IAuthService AuthService, ILogger<GetSupplierPaymentByIdQueryHandler> Logger) : IRequestHandler<GetSupplierPaymentByIdQuery, BaseApiResponse<SupplierPaymentDto>>
{
    public async Task<BaseApiResponse<SupplierPaymentDto>> Handle(GetSupplierPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(SupplierPayment), request.Id);
        var model = await UnitOfWork.GetRepository<SupplierPayment>().GetByIdWithSpec(new GetSupplierPaymentSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(SupplierPayment), request.Id);
        var names = await AuthService.GetUserNames();
        return BaseApiResponse<SupplierPaymentDto>.Success(SupplierPaymentDto.FromEntit(model, names));
    }
}
