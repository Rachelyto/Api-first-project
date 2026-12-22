using DTO;
using Entity;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration
{
    public class ProductsApiTests : IntegrationTestBase
    {
        private int _booksCategoryId;
        private int _gamesCategoryId;

        public ProductsApiTests(IntegrationTestFactory factory) : base(factory) { }

        private async Task SeedProductsAsync()
        {
            Category books = new Category { CategoryName = "Books" };
            Category games = new Category { CategoryName = "Games" };
            await SeedRangeAsync(
                CreateProduct("Chess set", "wooden board game", 80, games),
                CreateProduct("Atlas", "world maps", 50, books),
                CreateProduct("Dictionary", "english to hebrew", 30, books));
            _booksCategoryId = books.Id;
            _gamesCategoryId = games.Id;
        }

        private async Task<List<ProductDTO>> GetProductsAsync(string url)
        {
            HttpResponseMessage response = await Client.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<List<ProductDTO>>())!;
        }

        [Fact]
        public async Task GetProducts_WithoutQuery_ReturnsProductsWithCategoryNameOrderedByPrice()
        {
            await SeedProductsAsync();

            List<ProductDTO> products = await GetProductsAsync("api/Products");

            Assert.Equal(new[] { "Dictionary", "Atlas", "Chess set" }, products.Select(p => p.ProductName));
            Assert.Equal(new ProductDTO(products[0].Id, "Dictionary", 30, "Books", "english to hebrew"), products[0]);
        }

        // SQL Server's default collation ignores case; the in-memory provider used by the
        // repository unit tests does not, so only this test covers it.
        [Fact]
        public async Task GetProducts_NameSearchIgnoresCase()
        {
            await SeedProductsAsync();

            List<ProductDTO> products = await GetProductsAsync("api/Products?name=ATLAS");

            Assert.Equal(new[] { "Atlas" }, products.Select(p => p.ProductName));
        }

        [Fact]
        public async Task GetProducts_BindsEveryQueryFilter()
        {
            await SeedProductsAsync();

            List<ProductDTO> products = await GetProductsAsync(
                $"api/Products?desc=o&minPrice=40&maxPrice=100&categoriesId={_booksCategoryId}&categoriesId={_gamesCategoryId}");

            Assert.Equal(new[] { "Atlas", "Chess set" }, products.Select(p => p.ProductName));
        }

        [Fact]
        public async Task GetProducts_ReturnsRequestedPage()
        {
            await SeedProductsAsync();

            List<ProductDTO> products = await GetProductsAsync("api/Products?position=2&skip=2");

            Assert.Equal(new[] { "Chess set" }, products.Select(p => p.ProductName));
        }

        [Theory]
        [InlineData("api/Products?position=0")]
        [InlineData("api/Products?skip=0")]
        public async Task GetProducts_InvalidPaging_ReturnsBadRequest(string url)
        {
            HttpResponseMessage response = await Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
