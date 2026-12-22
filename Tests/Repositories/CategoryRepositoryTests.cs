using Entity;
using Repository;
using Tests.Helpers;

namespace Tests.Repositories
{
    public class CategoryRepositoryTests
    {
        private readonly string _databaseName = TestDbContextFactory.CreateDatabaseName();

        [Fact]
        public async Task GetAllCategories_ReturnsEveryCategory()
        {
            using (MyStoreDBContext seedContext = TestDbContextFactory.CreateContext(_databaseName))
            {
                seedContext.Categories.AddRange(
                    new Category { CategoryName = "Books" },
                    new Category { CategoryName = "Games" });
                await seedContext.SaveChangesAsync();
            }
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            CategoryRepository repository = new CategoryRepository(context);

            IEnumerable<Category> categories = await repository.GetAllCategories();

            Assert.Equal(new[] { "Books", "Games" }, categories.Select(c => c.CategoryName).OrderBy(n => n));
        }

        [Fact]
        public async Task GetAllCategories_WhenEmpty_ReturnsEmptyList()
        {
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            CategoryRepository repository = new CategoryRepository(context);

            IEnumerable<Category> categories = await repository.GetAllCategories();

            Assert.Empty(categories);
        }
    }
}
