using DTO;
using Entity;
using Moq;
using Service;
using Tests.Helpers;
using webAPI.Controllers;

namespace Tests.Controllers
{
    public class CategoriesControllerTests
    {
        [Fact]
        public async Task Get_ReturnsCategoriesAsDtos()
        {
            Mock<ICategoryService> serviceMock = new Mock<ICategoryService>();
            serviceMock.Setup(s => s.GetAllCategories()).ReturnsAsync(new List<Category>
            {
                new Category { Id = 1, CategoryName = "Books" },
                new Category { Id = 2, CategoryName = "Games" }
            });
            CategoriesController controller = new CategoriesController(serviceMock.Object, TestMapper.Create());

            IEnumerable<CategoryDTO> categories = await controller.Get();

            Assert.Equal(new[] { new CategoryDTO(1, "Books"), new CategoryDTO(2, "Games") }, categories);
        }
    }
}
