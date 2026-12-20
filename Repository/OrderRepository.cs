using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        MyStoreDBContext dbContext;
        public OrderRepository(MyStoreDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Order> AddOrder(Order order)
        {
            await dbContext.Orders.AddAsync(order);
            await dbContext.SaveChangesAsync();
            return await dbContext.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstAsync(o => o.Id == order.Id);

        }

        public async Task<Order> GetOrderById(int id)
        {
            return await dbContext.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        }
    }
}
