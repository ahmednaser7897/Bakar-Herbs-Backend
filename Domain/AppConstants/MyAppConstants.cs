namespace Domain.AppConstants;

public static class MyAppConstants
{
    public const string JwtConfigSectionName = "JwtConfig";
    public const string OwnerConfigSectionName = "OwnerAccount";
    public const string OtpConfigSectionName = "Otp";
    public const string DefaultConnection = "DefaultConnection";
    public const string CorsAllowAllPolicy = "AllowAll";
    public const string AuthRateLimitPolicy = "Auth";
    public const int PaginationPageSize = 10;
    public const int InitPaginationPageIndex = 1;
    public const string InvoiceNumberSequence = "CustomerInvoiceNumbers";
    public const string ProductCodeSequence = "ProductCodes";
    // Egyptian mobile number
    public const string PhonePattern = @"^01[0125]\d{8}$";
    public const string UploadsFolder = "uploads";
}
