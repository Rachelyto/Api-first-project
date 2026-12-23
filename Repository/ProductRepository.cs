using Entity;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        MyStoreDBContext dbContext;
        public ProductRepository(MyStoreDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        // position is the 1-based page number and skip is the page size.
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {
            bool isFilteredByCategory = categoriesId != null && categoriesId.Length > 0;
            int productsToSkip = (position - 1) * skip;

            return await dbContext.Products.Where(product =>
                 (desc == null || product.Description.Contains(desc))
                 && (name == null || product.ProductName.Contains(name))
                 && (minPrice == null || product.Price >= minPrice)
                 && (maxPrice == null || product.Price <= maxPrice)
                 && (!isFilteredByCategory || categoriesId!.Contains(product.CategoryId)))
                .OrderBy(product => product.Price)
                .ThenBy(product => product.Id)
                .Skip(productsToSkip)
                .Take(skip)
                .Include(product => product.Category)
                .ToListAsync();
        }
    }
}
