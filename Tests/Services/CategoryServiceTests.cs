using Entity;
using Moq;
using Repository;
using Service;

namespace Tests.Services
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetAllCategories_ReturnsCategoriesFromRepository()
        {
            List<Category> categories = new List<Category> { new Category { Id = 1, CategoryName = "Books" } };
            Mock<ICategoryRepository> repositoryMock = new Mock<ICategoryRepository>();
            repositoryMock.Setup(r => r.GetAllCategories()).ReturnsAsync(categories);
            CategoryService service = new CategoryService(repositoryMock.Object);

            IEnumerable<Category> result = await service.GetAllCategories();

            Assert.Same(categories, result);
        }
    }
}
