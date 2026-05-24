using Bristol.Models;
using Microsoft.EntityFrameworkCore;

namespace Bristol.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems => Set<PurchaseInvoiceItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name");
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("suppliers");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name");
            entity.Property(x => x.ContactPhone).HasColumnName("contact_phone");
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.FullName).HasColumnName("full_name");
            entity.Property(x => x.Position).HasColumnName("position");
            entity.HasIndex(x => x.FullName);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name");
            entity.Property(x => x.Sku).HasColumnName("sku");
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2);
            entity.Property(x => x.StockQuantity).HasColumnName("stock_quantity");
            entity.Property(x => x.ReorderLevel).HasColumnName("reorder_level");
            entity.Property(x => x.CategoryId).HasColumnName("category_id");
            entity.HasIndex(x => x.Sku).IsUnique();
        });

        modelBuilder.Entity<PurchaseInvoice>(entity =>
        {
            entity.ToTable("purchase_invoices");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.InvoiceNumber).HasColumnName("invoice_number");
            entity.Property(x => x.InvoiceDate).HasColumnName("invoice_date");
            entity.Property(x => x.SupplierId).HasColumnName("supplier_id");
        });

        modelBuilder.Entity<PurchaseInvoiceItem>(entity =>
        {
            entity.ToTable("purchase_invoice_items");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.UnitCost).HasColumnName("unit_cost").HasPrecision(12, 2);
            entity.Property(x => x.PurchaseInvoiceId).HasColumnName("purchase_invoice_id");
            entity.Property(x => x.ProductId).HasColumnName("product_id");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("sales");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.SaleDate).HasColumnName("sale_date");
            entity.Property(x => x.TotalAmount).HasColumnName("total_amount").HasPrecision(12, 2);
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.ToTable("sale_items");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2);
            entity.Property(x => x.LineTotal).HasColumnName("line_total").HasPrecision(12, 2);
            entity.Property(x => x.SaleId).HasColumnName("sale_id");
            entity.Property(x => x.ProductId).HasColumnName("product_id");
        });

        modelBuilder.Entity<Product>()
            .HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId);

        modelBuilder.Entity<PurchaseInvoice>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.PurchaseInvoices)
            .HasForeignKey(x => x.SupplierId);

        modelBuilder.Entity<PurchaseInvoiceItem>()
            .HasOne(x => x.PurchaseInvoice)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.PurchaseInvoiceId);

        modelBuilder.Entity<PurchaseInvoiceItem>()
            .HasOne(x => x.Product)
            .WithMany(x => x.PurchaseInvoiceItems)
            .HasForeignKey(x => x.ProductId);

        modelBuilder.Entity<Sale>()
            .HasOne(x => x.Employee)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.EmployeeId);

        modelBuilder.Entity<SaleItem>()
            .HasOne(x => x.Sale)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleId);

        modelBuilder.Entity<SaleItem>()
            .HasOne(x => x.Product)
            .WithMany(x => x.SaleItems)
            .HasForeignKey(x => x.ProductId);
    }
}
