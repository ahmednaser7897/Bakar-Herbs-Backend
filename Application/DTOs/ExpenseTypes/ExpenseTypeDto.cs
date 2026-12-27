using Domain.Entities;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.ExpenseTypes;

public class ExpenseTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }

    public static ExpenseTypeDto FromEntit(ExpenseType model)
    {
        return new ExpenseTypeDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            NameAr = model.NameAr,
            NameEn = model.NameEn,
        };
    }
}
