using Entity;
using Repository;

namespace Tests.Integration
{
    [Collection(IntegrationTestCollection.Name)]
    public abstract class IntegrationTestBase : IAsyncLifetime
    {
        protected const string StrongPassword = "Gr8-Lemon-Tractor-Window!";

        protected IntegrationTestFactory Factory { get; }
        protected HttpClient Client { get; }

        protected IntegrationTestBase(IntegrationTestFactory factory)
        {
            Factory = factory;
            Client = factory.CreateClient();
        }

        public Task InitializeAsync() => Factory.ResetDatabaseAsync();

        public Task DisposeAsync() => Task.CompletedTask;

        protected async Task<TEntity> SeedAsync<TEntity>(TEntity entity) where TEntity : class
        {
            await SeedRangeAsync(entity);
            return entity;
        }

        // Entities that share a related object (e.g. one Category) must be saved together,
        // or a second context would try to insert that object again.
        protected async Task SeedRangeAsync(params object[] entities)
        {
            await using MyStoreDBContext dbContext = Factory.CreateDbContext();
            dbContext.AddRange(entities);
            await dbContext.SaveChangesAsync();
        }

        protected Task<User> SeedUserAsync(string email = "dana@example.com") => SeedAsync(new User
        {
            FirstName = "Dana",
            LastName = "Levi",
            Email = email,
            Password = StrongPassword
        });

        protected static Product CreateProduct(string name, string description, double price, Category category) => new Product
        {
            ProductName = name,
            Description = description,
            ImageName = name + ".png",
            Price = price,
            Category = category
        };
    }
}
