using System.Collections.ObjectModel;
using Bristol.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bristol.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private StoreService? _storeService;

    public ObservableCollection<ProductRow> Products { get; } = [];
    public ObservableCollection<ProductRow> LowStockProducts { get; } = [];
    public ObservableCollection<PurchaseInvoiceRow> PurchaseInvoices { get; } = [];
    public ObservableCollection<SaleRow> Sales { get; } = [];
    public ObservableCollection<RevenueSaleRow> RevenueSales { get; } = [];
    public ObservableCollection<LookupItem> Categories { get; } = [];
    public ObservableCollection<LookupItem> Suppliers { get; } = [];
    public ObservableCollection<LookupItem> Employees { get; } = [];

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _statusMessage = "Инициализация приложения...";
    [ObservableProperty] private bool _isBusy;

    [ObservableProperty] private string _newProductName = string.Empty;
    [ObservableProperty] private string _newProductSku = string.Empty;
    [ObservableProperty] private decimal _newProductPrice = 100m;
    [ObservableProperty] private int _newProductStock = 10;
    [ObservableProperty] private int _newProductReorderLevel = 5;
    [ObservableProperty] private LookupItem? _selectedCategory;

    [ObservableProperty] private string _invoiceNumber = $"ПН-{DateTime.Now:HHmmss}";
    [ObservableProperty] private DateTimeOffset? _invoiceDate = DateTimeOffset.Now;
    [ObservableProperty] private LookupItem? _selectedSupplier;
    [ObservableProperty] private ProductRow? _selectedPurchaseProduct;
    [ObservableProperty] private int _purchaseQuantity = 1;
    [ObservableProperty] private decimal _purchaseUnitCost = 50m;

    [ObservableProperty] private LookupItem? _selectedEmployee;
    [ObservableProperty] private ProductRow? _selectedSaleProduct;
    [ObservableProperty] private int _saleQuantity = 1;
    [ObservableProperty] private decimal _calculatedSaleTotal;

    [ObservableProperty] private DateTimeOffset? _reportFrom = DateTimeOffset.Now.Date.AddDays(-7);
    [ObservableProperty] private DateTimeOffset? _reportTo = DateTimeOffset.Now.Date;
    [ObservableProperty] private decimal _periodRevenue;
    [ObservableProperty] private int _periodSalesCount;
    [ObservableProperty] private int _totalProductsCount;
    [ObservableProperty] private int _lowStockCount;

    public MainWindowViewModel()
    {
        _storeService = null;
        AttachPropertyObservers();
        SeedDesignData();
    }

    public MainWindowViewModel(string startupMessage)
    {
        _storeService = null;
        AttachPropertyObservers();
        StatusMessage = startupMessage;
    }

    public MainWindowViewModel(StoreService storeService)
    {
        _storeService = storeService;
        AttachPropertyObservers();
        _ = LoadAsync();
    }

    public async Task InitializeStoreAsync(StoreService storeService)
    {
        _storeService = storeService;
        StatusMessage = "Подключение к базе данных выполнено. Загружаем данные...";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (_storeService is null)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Загрузка данных из базы...";

            var snapshot = await _storeService.GetSnapshotAsync(
                ReportFrom?.Date ?? DateTime.Today.AddDays(-7),
                ReportTo?.Date ?? DateTime.Today,
                SearchText);

            ReplaceCollection(Products, snapshot.Products);
            ReplaceCollection(LowStockProducts, snapshot.LowStockProducts);
            ReplaceCollection(PurchaseInvoices, snapshot.Invoices);
            ReplaceCollection(Sales, snapshot.Sales);
            ReplaceCollection(RevenueSales, snapshot.RevenueSales);
            ReplaceCollection(Categories, snapshot.Categories);
            ReplaceCollection(Suppliers, snapshot.Suppliers);
            ReplaceCollection(Employees, snapshot.Employees);

            SelectedCategory ??= Categories.FirstOrDefault();
            SelectedSupplier ??= Suppliers.FirstOrDefault();
            SelectedEmployee ??= Employees.FirstOrDefault();
            SelectedPurchaseProduct ??= Products.FirstOrDefault();
            SelectedSaleProduct ??= Products.FirstOrDefault();

            TotalProductsCount = Products.Count;
            LowStockCount = LowStockProducts.Count;
            PeriodSalesCount = RevenueSales.Count;
            PeriodRevenue = RevenueSales.Sum(x => x.TotalAmount);

            RecalculateSaleTotal();
            StatusMessage = "Данные успешно загружены.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadAsync();
    }

    [RelayCommand]
    private async Task AddProductAsync()
    {
        if (SelectedCategory is null)
        {
            StatusMessage = "Выберите категорию для товара.";
            return;
        }

        try
        {
            IsBusy = true;
            await _storeService!.AddProductAsync(
                NewProductName,
                NewProductSku,
                NewProductPrice,
                NewProductStock,
                NewProductReorderLevel,
                SelectedCategory.Id);

            NewProductName = string.Empty;
            NewProductSku = string.Empty;
            NewProductPrice = 100m;
            NewProductStock = 10;
            NewProductReorderLevel = 5;
            StatusMessage = "Товар добавлен.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось добавить товар: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RegisterPurchaseAsync()
    {
        if (SelectedSupplier is null || SelectedPurchaseProduct is null || InvoiceDate is null)
        {
            StatusMessage = "Заполните данные накладной.";
            return;
        }

        try
        {
            IsBusy = true;
            await _storeService!.RegisterPurchaseInvoiceAsync(
                InvoiceNumber,
                InvoiceDate.Value.Date,
                SelectedSupplier.Id,
                SelectedPurchaseProduct.Id,
                PurchaseQuantity,
                PurchaseUnitCost);

            InvoiceNumber = $"ПН-{DateTime.Now:HHmmss}";
            PurchaseQuantity = 1;
            PurchaseUnitCost = 50m;
            StatusMessage = "Приходная накладная зарегистрирована.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось сохранить накладную: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RegisterSaleAsync()
    {
        if (SelectedEmployee is null || SelectedSaleProduct is null)
        {
            StatusMessage = "Выберите сотрудника и товар для продажи.";
            return;
        }

        try
        {
            IsBusy = true;
            await _storeService!.RegisterSaleAsync(
                SelectedEmployee.Id,
                SelectedSaleProduct.Id,
                SaleQuantity);

            SaleQuantity = 1;
            StatusMessage = $"Продажа оформлена на сумму {CalculatedSaleTotal:C}.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось оформить продажу: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task BuildRevenueReportAsync()
    {
        await LoadAsync();
        StatusMessage = "Отчет по выручке обновлен.";
    }

    private void RecalculateSaleTotal()
    {
        var unitPrice = SelectedSaleProduct?.UnitPrice ?? 0m;
        CalculatedSaleTotal = unitPrice * Math.Max(SaleQuantity, 0);
    }

    private void AttachPropertyObservers()
    {
        PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(SelectedSaleProduct) or nameof(SaleQuantity))
            {
                RecalculateSaleTotal();
            }
        };
    }

    private static void ReplaceCollection<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }

    private void SeedDesignData()
    {
        var category = new LookupItem(1, "Бакалея");
        var supplier = new LookupItem(1, "ООО СеверСнаб (+7)");
        var employee = new LookupItem(1, "Иванова Анна Сергеевна - Кассир");
        var product = new ProductRow(1, "Гречка 900г", "GRC-001", "Бакалея", 75m, 12, 8);

        Categories.Add(category);
        Suppliers.Add(supplier);
        Employees.Add(employee);
        Products.Add(product);
        LowStockProducts.Add(new ProductRow(2, "Шоколад темный", "SWT-001", "Сладости", 110m, 4, 6));
        PurchaseInvoices.Add(new PurchaseInvoiceRow("ПН-1001", DateTime.Today, "ООО СеверСнаб", 20, 1800m));
        Sales.Add(new SaleRow(1, DateTime.Now, "Иванова Анна Сергеевна", 3, 285m));
        RevenueSales.Add(new RevenueSaleRow(DateTime.Now, "Иванова Анна Сергеевна", 285m, "Гречка 900г x3"));

        SelectedCategory = category;
        SelectedSupplier = supplier;
        SelectedEmployee = employee;
        SelectedPurchaseProduct = product;
        SelectedSaleProduct = product;
        TotalProductsCount = Products.Count;
        LowStockCount = LowStockProducts.Count;
        PeriodSalesCount = RevenueSales.Count;
        PeriodRevenue = RevenueSales.Sum(x => x.TotalAmount);
        RecalculateSaleTotal();
    }
}
