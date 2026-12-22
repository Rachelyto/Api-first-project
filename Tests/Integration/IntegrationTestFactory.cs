using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Repository;

namespace Tests.Integration
{
    // Starts the whole API in memory against a throwaway SQL Server database.
    // One instance is shared by every class in IntegrationTestCollection.
    public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private const string ConnectionStringVariable = "INTEGRATION_TEST_CONNECTION_STRING";
        private const string DefaultConnectionString =
            "Server=.\\SQLEXPRESS;Database=MyStoreDB_IntegrationTests;Integrated Security=True;TrustServerCertificate=True;";
        private const string RequiredDatabaseNameMarker = "IntegrationTests";

        private readonly string _connectionString;

        public IntegrationTestFactory()
        {
            _connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DefaultConnectionString;
            EnsureTestDatabaseName(_connectionString);
        }

        // The factory drops this database, so refuse anything that could be the real store.
        private static void EnsureTestDatabaseName(string connectionString)
        {
            string databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            if (!databaseName.Contains(RequiredDatabaseNameMarker, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Integration tests delete their database, so its name must contain '{RequiredDatabaseNameMarker}'. Got '{databaseName}'.");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Not "home": skips appsettings.home.json (the real connection string) and Swagger.
            builder.UseEnvironment("IntegrationTests");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<MyStoreDBContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<MyStoreDBContext>>();
                services.AddDbContext<MyStoreDBContext>(options => options.UseSqlServer(_connectionString));
            });
        }

        public async Task InitializeAsync()
        {
            await using MyStoreDBContext dbContext = CreateDbContext();
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();
        }

        async Task IAsyncLifetime.DisposeAsync()
        {
            await using (MyStoreDBContext dbContext = CreateDbContext())
            {
                await dbContext.Database.EnsureDeletedAsync();
            }
            await base.DisposeAsync();
        }

        public MyStoreDBContext CreateDbContext() =>
            new MyStoreDBContext(new DbContextOptionsBuilder<MyStoreDBContext>().UseSqlServer(_connectionString).Options);

        // Children before parents, because of the foreign keys.
        public async Task ResetDatabaseAsync()
        {
            await using MyStoreDBContext dbContext = CreateDbContext();
            await dbContext.OrderItems.ExecuteDeleteAsync();
            await dbContext.Orders.ExecuteDeleteAsync();
            await dbContext.Products.ExecuteDeleteAsync();
            await dbContext.Categories.ExecuteDeleteAsync();
            await dbContext.Users.ExecuteDeleteAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory>
    {
        // Classes in one collection run one after another, so they can share the database.
        public const string Name = "Integration";
    }
}
