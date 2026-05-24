namespace Bristol.Data;

public class DatabaseInitializer(StoreDbContext dbContext)
{
    public async Task InitializeAsync()
    {
        await dbContext.Database.EnsureCreatedAsync();
    }
}
