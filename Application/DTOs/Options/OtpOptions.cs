namespace Application.DTOs.Options;

public class OtpOptions
{
    // TEMPORARY, for trying the app before WhatsApp is connected: everyone gets FixedCode.
    // Anyone who knows an admin's phone can then change the password, so turn it off before real shop data.
    public bool UseFixedCode { get; set; }
    public string FixedCode { get; set; } = "123456";
    public int LifeTimeMinutes { get; set; } = 10;
    public int MaxAttempts { get; set; } = 5;
}
