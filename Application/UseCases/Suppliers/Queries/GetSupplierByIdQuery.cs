using Application.DTOs.Response;
using Application.InterfacesServices;
using Application.DTOs.Suppliers;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.Suppliers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Suppliers.Queries;

public class GetSupplierByIdQuery(int id) : IRequest<BaseApiResponse<SupplierDto>>
{
    public int Id { get; set; } = id;
}

public class GetSupplierByIdQueryHandler(IUnitOfWork UnitOfWork, IReportService ReportService, ILogger<GetSupplierByIdQueryHandler> Logger) : IRequestHandler<GetSupplierByIdQuery, BaseApiResponse<SupplierDto>>
{
    public async Task<BaseApiResponse<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Getting {Entity} with Id {Id}", nameof(Supplier), request.Id);
        var model = await UnitOfWork.GetRepository<Supplier>().GetByIdWithSpec(new GetSupplierSpec(null), request.Id)
            ?? throw new NotFoundException(nameof(Supplier), request.Id);
        var totals = await ReportService.GetSupplierTotals([model.Id]);
        return BaseApiResponse<SupplierDto>.Success(SupplierDto.FromEntit(model, totals.GetValueOrDefault(model.Id)));
    }
}
