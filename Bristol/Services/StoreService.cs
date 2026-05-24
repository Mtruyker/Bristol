using Bristol.Data;
using Bristol.Models;
using Microsoft.EntityFrameworkCore;

namespace Bristol.Services;

public class StoreService(StoreDbContext dbContext)
{
    public async Task<StoreSnapshot> GetSnapshotAsync(DateTime reportFrom, DateTime reportTo, string? searchText)
    {
        var reportFromUtc = ToUtcStartOfDay(reportFrom);
        var reportToUtcExclusive = ToUtcStartOfDay(reportTo).AddDays(1);
        var normalizedSearch = searchText?.Trim();

        var productsQuery = dbContext.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            productsQuery = productsQuery.Where(x =>
                EF.Functions.ILike(x.Name, $"%{normalizedSearch}%") ||
                EF.Functions.ILike(x.Sku, $"%{normalizedSearch}%") ||
                EF.Functions.ILike(x.Category!.Name, $"%{normalizedSearch}%"));
        }

        var products = await productsQuery
            .OrderBy(x => x.Name)
            .Select(x => new ProductRow(
                x.Id,
                x.Name,
                x.Sku,
                x.Category!.Name,
                x.UnitPrice,
                x.StockQuantity,
                x.ReorderLevel))
            .ToListAsync();

        var categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new LookupItem(x.Id, x.Name))
            .ToListAsync();

        var suppliers = await dbContext.Suppliers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new LookupItem(x.Id, $"{x.Name} ({x.ContactPhone})"))
            .ToListAsync();

        var employees = await dbContext.Employees
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .Select(x => new LookupItem(x.Id, $"{x.FullName} - {x.Position}"))
            .ToListAsync();

        var invoices = await dbContext.PurchaseInvoices
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.InvoiceDate)
            .Take(10)
            .Select(x => new PurchaseInvoiceRow(
                x.InvoiceNumber,
                x.InvoiceDate,
                x.Supplier!.Name,
                x.Items.Sum(i => i.Quantity),
                x.Items.Sum(i => i.Quantity * i.UnitCost)))
            .ToListAsync();

        var sales = await dbContext.Sales
            .AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.SaleDate)
            .Take(15)
            .Select(x => new SaleRow(
                x.Id,
                x.SaleDate,
                x.Employee!.FullName,
                x.Items.Sum(i => i.Quantity),
                x.TotalAmount))
            .ToListAsync();

        var lowStockProducts = products
            .Where(x => x.StockQuantity <= x.ReorderLevel)
            .OrderBy(x => x.StockQuantity)
            .ToList();

        var revenueSales = await dbContext.Sales
            .AsNoTracking()
            .Where(x => x.SaleDate >= reportFromUtc && x.SaleDate < reportToUtcExclusive)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Employee)
            .OrderBy(x => x.SaleDate)
            .Select(x => new RevenueSaleRow(
                x.SaleDate,
                x.Employee!.FullName,
                x.TotalAmount,
                string.Join(", ", x.Items.Select(i => $"{i.Product!.Name} x{i.Quantity}"))))
            .ToListAsync();

        return new StoreSnapshot(
            products,
            categories,
            suppliers,
            employees,
            invoices,
            sales,
            lowStockProducts,
            revenueSales);
    }

    public async Task AddProductAsync(string name, string sku, decimal unitPrice, int stockQuantity, int reorderLevel, int categoryId)
    {
        var product = new Product
        {
            Name = name.Trim(),
            Sku = sku.Trim(),
            UnitPrice = unitPrice,
            StockQuantity = stockQuantity,
            ReorderLevel = reorderLevel,
            CategoryId = categoryId
        };

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
    }

    public async Task RegisterPurchaseInvoiceAsync(string invoiceNumber, DateTime invoiceDate, int supplierId, int productId, int quantity, decimal unitCost)
    {
        var product = await dbContext.Products.FirstAsync(x => x.Id == productId);

        var invoice = new PurchaseInvoice
        {
            InvoiceNumber = invoiceNumber.Trim(),
            InvoiceDate = invoiceDate,
            SupplierId = supplierId,
            Items =
            {
                new PurchaseInvoiceItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitCost = unitCost
                }
            }
        };

        product.StockQuantity += quantity;

        dbContext.PurchaseInvoices.Add(invoice);
        await dbContext.SaveChangesAsync();
    }

    public async Task RegisterSaleAsync(int employeeId, int productId, int quantity)
    {
        var product = await dbContext.Products.FirstAsync(x => x.Id == productId);

        if (product.StockQuantity < quantity)
        {
            throw new InvalidOperationException("Недостаточно товара на складе для оформления продажи.");
        }

        var total = product.UnitPrice * quantity;
        var sale = new Sale
        {
            EmployeeId = employeeId,
            SaleDate = DateTime.UtcNow,
            TotalAmount = total,
            Items =
            {
                new SaleItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.UnitPrice,
                    LineTotal = total
                }
            }
        };

        product.StockQuantity -= quantity;
        dbContext.Sales.Add(sale);
        await dbContext.SaveChangesAsync();
    }

    private static DateTime ToUtcStartOfDay(DateTime value)
    {
        var date = value.Date;
        return date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
        };
    }
}

public record LookupItem(int Id, string DisplayName);

public record ProductRow(
    int Id,
    string Name,
    string Sku,
    string Category,
    decimal UnitPrice,
    int StockQuantity,
    int ReorderLevel);

public record PurchaseInvoiceRow(
    string InvoiceNumber,
    DateTime InvoiceDate,
    string SupplierName,
    int TotalItems,
    decimal TotalCost);

public record SaleRow(
    int Id,
    DateTime SaleDate,
    string EmployeeName,
    int TotalItems,
    decimal TotalAmount);

public record RevenueSaleRow(
    DateTime SaleDate,
    string EmployeeName,
    decimal TotalAmount,
    string ItemsDescription);

public record StoreSnapshot(
    IReadOnlyList<ProductRow> Products,
    IReadOnlyList<LookupItem> Categories,
    IReadOnlyList<LookupItem> Suppliers,
    IReadOnlyList<LookupItem> Employees,
    IReadOnlyList<PurchaseInvoiceRow> Invoices,
    IReadOnlyList<SaleRow> Sales,
    IReadOnlyList<ProductRow> LowStockProducts,
    IReadOnlyList<RevenueSaleRow> RevenueSales);
