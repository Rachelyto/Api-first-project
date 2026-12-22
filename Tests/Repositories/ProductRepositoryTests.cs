using Entity;
using Repository;
using Tests.Helpers;

namespace Tests.Repositories
{
    public class ProductRepositoryTests
    {
        private readonly string _databaseName = TestDbContextFactory.CreateDatabaseName();
        private int _booksCategoryId;
        private int _gamesCategoryId;

        private async Task SeedProductsAsync()
        {
            using MyStoreDBContext seedContext = TestDbContextFactory.CreateContext(_databaseName);
            Category books = new Category { CategoryName = "Books" };
            Category games = new Category { CategoryName = "Games" };
            seedContext.Products.AddRange(
                CreateProduct("Chess set", "wooden board game", 80, games),
                CreateProduct("Atlas", "world maps", 50, books),
                CreateProduct("Dictionary", "english to hebrew", 30, books));
            await seedContext.SaveChangesAsync();
            _booksCategoryId = books.Id;
            _gamesCategoryId = games.Id;
        }

        private static Product CreateProduct(string name, string description, double price, Category category) => new Product
        {
            ProductName = name,
            Description = description,
            ImageName = name + ".png",
            Price = price,
            Category = category
        };

        private async Task<List<string>> GetProductNamesAsync(string? name = null, int? minPrice = null, int? maxPrice = null, string? desc = null, int[]? categoriesId = null)
        {
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            ProductRepository repository = new ProductRepository(context);
            IEnumerable<Product> products = await repository.GetAllProducts(name, minPrice, maxPrice, desc, categoriesId ?? Array.Empty<int>());
            return products.Select(p => p.ProductName).ToList();
        }

        [Fact]
        public async Task GetAllProducts_WithoutFilters_ReturnsAllOrderedByPrice()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync();

            Assert.Equal(new[] { "Dictionary", "Atlas", "Chess set" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_IncludesCategory()
        {
            await SeedProductsAsync();
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            ProductRepository repository = new ProductRepository(context);

            IEnumerable<Product> products = await repository.GetAllProducts(null, null, null, null, Array.Empty<int>());

            Assert.All(products, p => Assert.NotNull(p.Category));
        }

        [Fact]
        public async Task GetAllProducts_FiltersByName()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(name: "Atl");

            Assert.Equal(new[] { "Atlas" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_FiltersByDescription()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(desc: "board");

            Assert.Equal(new[] { "Chess set" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_FiltersByPriceRange()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(minPrice: 40, maxPrice: 60);

            Assert.Equal(new[] { "Atlas" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_FiltersByCategories()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(categoriesId: new[] { _booksCategoryId });

            Assert.Equal(new[] { "Dictionary", "Atlas" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_CombinesFilters()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(minPrice: 40, categoriesId: new[] { _booksCategoryId, _gamesCategoryId });

            Assert.Equal(new[] { "Atlas", "Chess set" }, productNames);
        }

        [Fact]
        public async Task GetAllProducts_WhenCategoriesIdIsNull_DoesNotFilterByCategory()
        {
            await SeedProductsAsync();
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            ProductRepository repository = new ProductRepository(context);

            IEnumerable<Product> products = await repository.GetAllProducts(null, null, null, null, null);

            Assert.Equal(3, products.Count());
        }

        [Theory]
        [InlineData(1, 2, new[] { "Dictionary", "Atlas" })]
        [InlineData(2, 2, new[] { "Chess set" })]
        [InlineData(3, 2, new string[0])]
        [InlineData(2, 1, new[] { "Atlas" })]
        public async Task GetAllProducts_ReturnsRequestedPage(int position, int pageSize, string[] expectedNames)
        {
            await SeedProductsAsync();
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            ProductRepository repository = new ProductRepository(context);

            IEnumerable<Product> products = await repository.GetAllProducts(null, null, null, null, null, position, pageSize);

            Assert.Equal(expectedNames, products.Select(p => p.ProductName));
        }

        [Fact]
        public async Task GetAllProducts_PagesAfterFiltering()
        {
            await SeedProductsAsync();
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            ProductRepository repository = new ProductRepository(context);

            IEnumerable<Product> products = await repository.GetAllProducts(null, null, null, null, new[] { _booksCategoryId }, 2, 1);

            Assert.Equal(new[] { "Atlas" }, products.Select(p => p.ProductName));
        }

        [Fact]
        public async Task GetAllProducts_WhenNothingMatches_ReturnsEmptyList()
        {
            await SeedProductsAsync();

            List<string> productNames = await GetProductNamesAsync(name: "no such product");

            Assert.Empty(productNames);
        }
    }
}
