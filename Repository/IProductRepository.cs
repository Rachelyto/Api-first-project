using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8);
    }
}
