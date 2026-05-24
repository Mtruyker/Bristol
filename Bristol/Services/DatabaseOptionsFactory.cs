using Microsoft.Extensions.Configuration;

namespace Bristol.Services;

public static class DatabaseOptionsFactory
{
    public static DatabaseOptions Create()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var connectionString =
            configuration.GetConnectionString("StoreDb") ??
            Environment.GetEnvironmentVariable("STOREDB_CONNECTIONSTRING") ??
            "Host=localhost;Port=5432;Database=store_sales_db;Username=postgres;Password=284650";

        return new DatabaseOptions
        {
            ConnectionString = connectionString
        };
    }
}
