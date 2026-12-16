using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        MyStoreDBContext dbContext;
        public ProductRepository(MyStoreDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {

            return await dbContext.Products.Where(product =>
                 (desc == null ? (true) : (product.Description.Contains(desc)))
                 && (name == null ? (true) : (product.ProductName.Contains(name)))
                 && ((minPrice == null) ? (true) : (product.Price >= minPrice))
                 && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
                 && ((categoriesId.Length == 0) ? (true) : (categoriesId.Contains(product.CategoryId))))
                .OrderBy(product => product.Price).Include(p => p.Category).ToListAsync();
    
        }
    }
}
