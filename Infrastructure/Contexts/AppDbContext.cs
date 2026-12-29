using Domain.AppConstants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    // One DbSet per entity
    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<ProductUnit> Units { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ProductPack> ProductPacks { get; set; }
    public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
    public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }
    public DbSet<PurchaseInvoiceImage> PurchaseInvoiceImages { get; set; }
    public DbSet<SupplierPayment> SupplierPayments { get; set; }
    public DbSet<PurchaseReturn> PurchaseReturns { get; set; }
    public DbSet<PurchaseReturnItem> PurchaseReturnItems { get; set; }
    public DbSet<DailySale> DailySales { get; set; }
    public DbSet<ExpenseType> ExpenseTypes { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<WorkerAdvance> WorkerAdvances { get; set; }
    public DbSet<OwnerWithdrawal> OwnerWithdrawals { get; set; }
    public DbSet<Offer> Offers { get; set; }
    public DbSet<OfferItem> OfferItems { get; set; }
    public DbSet<CustomerInvoice> CustomerInvoices { get; set; }
    public DbSet<CustomerInvoiceItem> CustomerInvoiceItems { get; set; }
    public DbSet<Shortage> Shortages { get; set; }
    public DbSet<ShopSetting> ShopSettings { get; set; }
    public DbSet<OtpCode> OtpCodes { get; set; }
    public DbSet<UserAddress> UserAddresses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // A sequence is a counter in SQL Server: two invoices saved together never get the same number
        modelBuilder.HasSequence<int>(MyAppConstants.InvoiceNumberSequence).StartsAt(1001);
        modelBuilder.HasSequence<int>(MyAppConstants.ProductCodeSequence).StartsAt(10001);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
