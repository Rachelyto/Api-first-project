using DTO;
using Entity;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration
{
    public class OrdersApiTests : IntegrationTestBase
    {
        public OrdersApiTests(IntegrationTestFactory factory) : base(factory) { }

        private async Task<(User user, Product product)> SeedUserAndProductAsync()
        {
            User user = await SeedUserAsync();
            Product product = await SeedAsync(CreateProduct("Notebook", "A5 lined", 12, new Category { CategoryName = "Stationery" }));
            return (user, product);
        }

        [Fact]
        public async Task PostOrder_ValidOrder_ReturnsCreatedWithProductNamesAndSavesItems()
        {
            (User user, Product product) = await SeedUserAndProductAsync();
            OrderDTORequest orderRequest = new OrderDTORequest(user.Id, new DateTime(2026, 12, 1), 24,
                new List<OrderItemDTORequest> { new OrderItemDTORequest(product.Id, 2) });

            HttpResponseMessage response = await Client.PostAsJsonAsync("api/Orders", orderRequest);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            OrderDTOResponse? createdOrder = await response.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.Equal(user.Id, createdOrder!.UserId);
            Assert.Equal(24, createdOrder.Sum);
            Assert.Equal(new OrderItemDTOResponse("Notebook", 2), Assert.Single(createdOrder.OrderItems));
            Assert.EndsWith($"/api/Orders/{createdOrder.Id}", response.Headers.Location!.ToString());

            await using var dbContext = Factory.CreateDbContext();
            OrderItem storedItem = await dbContext.OrderItems.SingleAsync();
            Assert.Equal(createdOrder.Id, storedItem.OrderId);
        }

        [Fact]
        public async Task GetOrder_WhenExists_ReturnsOrderWithItems()
        {
            (User user, Product product) = await SeedUserAndProductAsync();
            Order order = await SeedAsync(new Order
            {
                UserId = user.Id,
                Date = new DateTime(2026, 12, 1),
                Sum = 12,
                OrderItems = { new OrderItem { ProductId = product.Id, Quantity = 1 } }
            });

            HttpResponseMessage response = await Client.GetAsync($"api/Orders/{order.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            OrderDTOResponse? foundOrder = await response.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.Equal(order.Id, foundOrder!.Id);
            Assert.Equal(new OrderItemDTOResponse("Notebook", 1), Assert.Single(foundOrder.OrderItems));
        }

        [Fact]
        public async Task GetOrder_WhenMissing_ReturnsNoContent()
        {
            HttpResponseMessage response = await Client.GetAsync("api/Orders/999999");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
