using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Markup.Xaml;
using Bristol.Data;
using Bristol.Services;
using Bristol.ViewModels;
using Bristol.Views;
using Microsoft.EntityFrameworkCore;

namespace Bristol;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();

            var viewModel = new MainWindowViewModel("Подготовка приложения и подключение к базе данных...");

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };

            _ = Task.Run(async () =>
            {
                try
                {
                    var databaseOptions = DatabaseOptionsFactory.Create();
                    var dbContextOptions = new DbContextOptionsBuilder<StoreDbContext>()
                        .UseNpgsql(databaseOptions.ConnectionString)
                        .Options;

                    await using var initializerContext = new StoreDbContext(dbContextOptions);
                    var initializer = new DatabaseInitializer(initializerContext);
                    await initializer.InitializeAsync();

                    var storeService = new StoreService(new StoreDbContext(dbContextOptions));
                    await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(
                        () => viewModel.InitializeStoreAsync(storeService));
                }
                catch (Exception ex)
                {
                    await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        viewModel.StatusMessage =
                            "Не удалось подключиться к PostgreSQL или прочитать БД. " +
                            "Проверьте строку подключения и выполните SQL-скрипт. " +
                            $"Детали: {ex.Message}";
                    });
                }
            });
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}
