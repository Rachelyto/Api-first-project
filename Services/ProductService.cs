using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
   
    public class ProductService : IProductService
    {
        private readonly IProductRepository repository;
        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }
        public async Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {
            return await repository.GetAllProducts(name, minPrice, maxPrice, desc, categoriesId, position, skip);
        }
    }
}
