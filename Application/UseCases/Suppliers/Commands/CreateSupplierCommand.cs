using Application.DTOs.Response;
using Application.DTOs.Suppliers;
using Domain.Entities;
using Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Suppliers.Commands;

// Returns the new id
public class CreateSupplierCommand : IRequest<BaseApiResponse<int>>
{
    public required CreateSupplierDto Dto { get; set; }
}

public class CreateSupplierCommandHandler(IUnitOfWork UnitOfWork, ILogger<CreateSupplierCommandHandler> Logger) : IRequestHandler<CreateSupplierCommand, BaseApiResponse<int>>
{
    public async Task<BaseApiResponse<int>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating {Entity}", nameof(Supplier));
        var model = request.Dto.ToEntit();
        await UnitOfWork.GetRepository<Supplier>().Add(model);
        var state = await UnitOfWork.Complete();
        return state > 0 ? BaseApiResponse<int>.Success(model.Id, "Saved successfully") : BaseApiResponse<int>.Fail("Failed");
    }
}
