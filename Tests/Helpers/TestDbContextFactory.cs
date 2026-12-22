using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.Helpers
{
    public static class TestDbContextFactory
    {
        // Each test gets its own database name so tests never see each other's data.
        public static string CreateDatabaseName() => Guid.NewGuid().ToString();

        // A new context per call lets a test seed in one context and act in another,
        // the way each HTTP request gets its own context in the running app.
        public static MyStoreDBContext CreateContext(string databaseName)
        {
            DbContextOptions<MyStoreDBContext> options = new DbContextOptionsBuilder<MyStoreDBContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;
            return new MyStoreDBContext(options);
        }
    }
}
