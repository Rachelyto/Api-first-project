using Entity;
using Moq;
using Repository;
using Service;

namespace Tests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProducts_PassesEveryFilterToRepository()
        {
            int[] categoriesId = { 1, 2 };
            List<Product> products = new List<Product> { new Product { Id = 1, ProductName = "Atlas" } };
            Mock<IProductRepository> repositoryMock = new Mock<IProductRepository>();
            repositoryMock
                .Setup(r => r.GetAllProducts("atl", 10, 100, "maps", categoriesId, 2, 4))
                .ReturnsAsync(products);
            ProductService service = new ProductService(repositoryMock.Object);

            IEnumerable<Product>? result = await service.GetAllProducts("atl", 10, 100, "maps", categoriesId, 2, 4);

            Assert.Same(products, result);
            repositoryMock.Verify(r => r.GetAllProducts("atl", 10, 100, "maps", categoriesId, 2, 4), Times.Once);
        }

        [Theory]
        [InlineData(0, 8)]
        [InlineData(-1, 8)]
        [InlineData(1, 0)]
        [InlineData(1, -5)]
        public async Task GetAllProducts_InvalidPaging_ReturnsNullWithoutQuerying(int position, int pageSize)
        {
            Mock<IProductRepository> repositoryMock = new Mock<IProductRepository>();
            ProductService service = new ProductService(repositoryMock.Object);

            IEnumerable<Product>? result = await service.GetAllProducts(null, null, null, null, null, position, pageSize);

            Assert.Null(result);
            repositoryMock.Verify(r => r.GetAllProducts(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int[]?>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }
    }
}
