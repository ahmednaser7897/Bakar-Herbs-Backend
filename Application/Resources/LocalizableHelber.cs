namespace Application.Resources;

public static class LocalizableHelber
{
    // The English name is optional: without it, or when the app is in Arabic, the Arabic one is used
    public static string GetLocalized(string? nameEn, string? nameAr)
    {
        var culture = Thread.CurrentThread.CurrentUICulture;
        var isArabic = culture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);
        return isArabic || string.IsNullOrWhiteSpace(nameEn) ? nameAr ?? "" : nameEn;
    }
}
