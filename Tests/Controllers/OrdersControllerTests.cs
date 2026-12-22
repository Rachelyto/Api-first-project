using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using Tests.Helpers;
using webAPI.Controllers;

namespace Tests.Controllers
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _serviceMock = new Mock<IOrderService>();
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _controller = new OrdersController(_serviceMock.Object, TestMapper.Create());
        }

        private static Order CreateSavedOrder() => new Order
        {
            Id = 7,
            UserId = 3,
            Sum = 24,
            OrderItems =
            {
                new OrderItem { ProductId = 1, Quantity = 2, Product = new Product { Id = 1, ProductName = "Notebook" } }
            }
        };

        [Fact]
        public async Task GetById_WhenOrderExists_ReturnsOkWithItemProductNames()
        {
            _serviceMock.Setup(s => s.GetOrderById(7)).ReturnsAsync(CreateSavedOrder());

            ActionResult<OrderDTOResponse> result = await _controller.Get(7);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            OrderDTOResponse orderResponse = Assert.IsType<OrderDTOResponse>(okResult.Value);
            Assert.Equal(7, orderResponse.Id);
            Assert.Equal(3, orderResponse.UserId);
            Assert.Equal(24, orderResponse.Sum);
            Assert.Equal(new OrderItemDTOResponse("Notebook", 2), Assert.Single(orderResponse.OrderItems));
        }

        // Legacy behaviour: a missing order returns 204, not the 404 the coding rules ask for.
        [Fact]
        public async Task GetById_WhenOrderMissing_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.GetOrderById(It.IsAny<int>())).ReturnsAsync((Order)null!);

            ActionResult<OrderDTOResponse> result = await _controller.Get(999);

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Post_WhenOrderSaved_ReturnsCreatedAtNewOrderId()
        {
            OrderDTORequest orderRequest = new OrderDTORequest(3, new DateTime(2026, 1, 1), 24, new List<OrderItemDTORequest> { new OrderItemDTORequest(1, 2) });
            _serviceMock
                .Setup(s => s.AddOrder(It.Is<Order>(o => o.UserId == 3 && o.Sum == 24 && o.OrderItems.Single().ProductId == 1)))
                .ReturnsAsync(CreateSavedOrder());

            ActionResult<OrderDTOResponse> result = await _controller.Post(orderRequest);

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), createdResult.ActionName);
            Assert.Equal(7, createdResult.RouteValues!["id"]);
            Assert.Equal(7, Assert.IsType<OrderDTOResponse>(createdResult.Value).Id);
        }

        [Fact]
        public async Task Post_WhenServiceReturnsNull_ReturnsBadRequest()
        {
            OrderDTORequest orderRequest = new OrderDTORequest(3, DateTime.Now, 0, new List<OrderItemDTORequest>());
            _serviceMock.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

            ActionResult<OrderDTOResponse> result = await _controller.Post(orderRequest);

            Assert.IsType<BadRequestResult>(result.Result);
        }
    }
}
