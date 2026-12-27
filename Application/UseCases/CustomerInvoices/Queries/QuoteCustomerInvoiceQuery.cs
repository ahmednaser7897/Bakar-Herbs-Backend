using Application.DTOs.CustomerInvoices;
using Application.DTOs.Response;
using Application.InterfacesServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.CustomerInvoices.Queries;

// The same calculation as saving, without saving: the app shows it while the invoice is being written
public class QuoteCustomerInvoiceQuery(CreateCustomerInvoiceDto dto) : IRequest<BaseApiResponse<CustomerInvoiceDto>>
{
    public CreateCustomerInvoiceDto Dto { get; set; } = dto;
}

public class QuoteCustomerInvoiceQueryHandler(ICustomerInvoiceService Service, ILogger<QuoteCustomerInvoiceQueryHandler> Logger) : IRequestHandler<QuoteCustomerInvoiceQuery, BaseApiResponse<CustomerInvoiceDto>>
{
    public async Task<BaseApiResponse<CustomerInvoiceDto>> Handle(QuoteCustomerInvoiceQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Pricing {Count} lines", request.Dto.Items.Count);
        var (invoice, costs) = await Service.Price(request.Dto);
        var dto = CustomerInvoiceDto.FromEntit(invoice, new Dictionary<string, string>());
        dto.Items = [.. invoice.Items.Select((x, i) => CustomerLineDto.FromEntit(x, isBelowCost: x.LineTotal < costs[i]))];
        // The discount can push the whole invoice below its cost even when every line is fine
        dto.IsBelowCost = costs.All(x => x != null) && invoice.Total < costs.Sum();
        return BaseApiResponse<CustomerInvoiceDto>.Success(dto);
    }
}
