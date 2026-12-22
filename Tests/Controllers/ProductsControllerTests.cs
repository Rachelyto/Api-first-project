using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using Tests.Helpers;
using webAPI.Controllers;

namespace Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _serviceMock = new Mock<IProductService>();
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _controller = new ProductsController(_serviceMock.Object, TestMapper.Create());
        }

        private void SetupServiceToReturn(IEnumerable<Product>? products) =>
            _serviceMock
                .Setup(s => s.GetAllProducts(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int[]?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(products);

        [Fact]
        public async Task Get_PassesFiltersAndReturnsOkWithProductDtos()
        {
            int[] categoriesId = { 2 };
            _serviceMock
                .Setup(s => s.GetAllProducts("atl", 10, 100, "maps", categoriesId, 3, 5))
                .ReturnsAsync(new List<Product>
                {
                    new Product
                    {
                        Id = 4,
                        ProductName = "Atlas",
                        Price = 50,
                        Description = "world maps",
                        Category = new Category { Id = 2, CategoryName = "Books" }
                    }
                });

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get("atl", 10, 100, "maps", categoriesId, 3, 5);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<ProductDTO> products = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value);
            Assert.Equal(new ProductDTO(4, "Atlas", 50, "Books", "world maps"), Assert.Single(products));
        }

        [Fact]
        public async Task Get_WhenNoProducts_ReturnsOkWithEmptyList()
        {
            SetupServiceToReturn(new List<Product>());

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(null, null, null, null, null);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value));
        }

        [Fact]
        public async Task Get_WhenPagingInvalid_ReturnsBadRequest()
        {
            SetupServiceToReturn(null);

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(null, null, null, null, null, 0, 8);

            Assert.IsType<BadRequestResult>(result.Result);
        }
    }
}
