# Bakar Herbs API

Backend of the attara shop: products, purchases, suppliers, daily money, offers, customer invoices and reports.
.NET 10, SQL Server. The endpoints are in [API_CONTRACT.md](API_CONTRACT.md).

## Run it

1. Secrets (once on each computer). They live outside the project, so they never reach git:

```powershell
dotnet user-secrets set "JwtConfig:Key" "<random text, 32 characters or more>" --project Presentation
dotnet user-secrets set "OwnerAccount:Phone" "<owner phone>" --project Presentation
dotnet user-secrets set "OwnerAccount:Password" "<8 characters or more, with a letter and a number>" --project Presentation
```

`dotnet user-secrets list --project Presentation` shows them. The owner account is created at the first start.

2. Database: `dotnet ef database update -p Infrastructure -s Presentation`
3. Start: `dotnet run --project Presentation`, then open http://localhost:5131/swagger

The phone app reaches it from the Android emulator at `http://10.0.2.2:5131`. For a real phone on USB run `adb reverse tcp:5131 tcp:5131` and use `http://localhost:5131`.

Tests: `dotnet test`

## Before entering real shop data

- **Turn off the fixed code.** `Otp:UseFixedCode` is true only in `appsettings.Development.json`. While it is on, anyone who knows an admin's phone can change the password. When it is off, "forgot password" needs a real `IOtpSender` (WhatsApp) in `Infrastructure/ExternalServices/WhatsAppOtpSender.cs`.
- Set the secrets as environment variables on the server: `JwtConfig__Key`, `ConnectionStrings__DefaultConnection`, `OwnerAccount__Phone`, `OwnerAccount__Password`. Use HTTPS.
- Back up the database and `Presentation/wwwroot/uploads` together: the images are files, not rows.
- MediatR needs a license key in production. Check https://luckypennysoftware.com for the free community license.
