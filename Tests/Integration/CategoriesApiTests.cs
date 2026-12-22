using DTO;
using Entity;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration
{
    public class CategoriesApiTests : IntegrationTestBase
    {
        public CategoriesApiTests(IntegrationTestFactory factory) : base(factory) { }

        [Fact]
        public async Task GetCategories_ReturnsEveryCategory()
        {
            await SeedAsync(new Category { CategoryName = "Books" });
            await SeedAsync(new Category { CategoryName = "Games" });

            HttpResponseMessage response = await Client.GetAsync("api/Categories");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<CategoryDTO>? categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();
            Assert.Equal(new[] { "Books", "Games" }, categories!.Select(c => c.CategoryName).OrderBy(n => n));
        }

        [Fact]
        public async Task GetCategories_WhenEmpty_ReturnsEmptyList()
        {
            HttpResponseMessage response = await Client.GetAsync("api/Categories");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Empty((await response.Content.ReadFromJsonAsync<List<CategoryDTO>>())!);
        }
    }
}
