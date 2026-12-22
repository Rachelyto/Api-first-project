using Entity;
using Repository;
using Tests.Helpers;

namespace Tests.Repositories
{
    public class OrderRepositoryTests
    {
        private readonly string _databaseName = TestDbContextFactory.CreateDatabaseName();

        private async Task<Product> SeedProductAsync()
        {
            using MyStoreDBContext seedContext = TestDbContextFactory.CreateContext(_databaseName);
            Product product = new Product
            {
                ProductName = "Notebook",
                Description = "A5 lined",
                ImageName = "notebook.png",
                Price = 12,
                Category = new Category { CategoryName = "Stationery" }
            };
            seedContext.Products.Add(product);
            await seedContext.SaveChangesAsync();
            return product;
        }

        [Fact]
        public async Task AddOrder_SavesOrderAndReturnsItWithItemProducts()
        {
            Product product = await SeedProductAsync();
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            OrderRepository repository = new OrderRepository(context);
            Order order = new Order
            {
                UserId = 1,
                Date = new DateTime(2026, 1, 1),
                Sum = 24,
                OrderItems = { new OrderItem { ProductId = product.Id, Quantity = 2 } }
            };

            Order createdOrder = await repository.AddOrder(order);

            Assert.NotEqual(0, createdOrder.Id);
            OrderItem createdItem = Assert.Single(createdOrder.OrderItems);
            Assert.Equal("Notebook", createdItem.Product.ProductName);
            using MyStoreDBContext verifyContext = TestDbContextFactory.CreateContext(_databaseName);
            Assert.Equal(1, verifyContext.Orders.Count());
        }

        [Fact]
        public async Task GetOrderById_WhenOrderExists_ReturnsOrderWithItemProducts()
        {
            Product product = await SeedProductAsync();
            int orderId;
            using (MyStoreDBContext seedContext = TestDbContextFactory.CreateContext(_databaseName))
            {
                Order order = new Order
                {
                    UserId = 1,
                    Sum = 12,
                    OrderItems = { new OrderItem { ProductId = product.Id, Quantity = 1 } }
                };
                seedContext.Orders.Add(order);
                await seedContext.SaveChangesAsync();
                orderId = order.Id;
            }
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            OrderRepository repository = new OrderRepository(context);

            Order foundOrder = await repository.GetOrderById(orderId);

            Assert.NotNull(foundOrder);
            Assert.Equal(12, foundOrder.Sum);
            Assert.Equal("Notebook", Assert.Single(foundOrder.OrderItems).Product.ProductName);
        }

        [Fact]
        public async Task GetOrderById_WhenOrderMissing_ReturnsNull()
        {
            using MyStoreDBContext context = TestDbContextFactory.CreateContext(_databaseName);
            OrderRepository repository = new OrderRepository(context);

            Order foundOrder = await repository.GetOrderById(999);

            Assert.Null(foundOrder);
        }
    }
}
