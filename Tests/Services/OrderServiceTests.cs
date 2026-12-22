using Entity;
using Moq;
using Repository;
using Service;

namespace Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _repositoryMock = new Mock<IOrderRepository>();
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _service = new OrderService(_repositoryMock.Object);
        }

        [Fact]
        public async Task AddOrder_ReturnsOrderSavedByRepository()
        {
            Order order = new Order { UserId = 1, Sum = 10 };
            Order savedOrder = new Order { Id = 7, UserId = 1, Sum = 10 };
            _repositoryMock.Setup(r => r.AddOrder(order)).ReturnsAsync(savedOrder);

            Order result = await _service.AddOrder(order);

            Assert.Same(savedOrder, result);
        }

        [Fact]
        public async Task GetOrderById_ReturnsOrderFromRepository()
        {
            Order order = new Order { Id = 7 };
            _repositoryMock.Setup(r => r.GetOrderById(7)).ReturnsAsync(order);

            Order result = await _service.GetOrderById(7);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetOrderById_WhenRepositoryFindsNothing_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetOrderById(It.IsAny<int>())).ReturnsAsync((Order)null!);

            Order result = await _service.GetOrderById(999);

            Assert.Null(result);
        }
    }
}
