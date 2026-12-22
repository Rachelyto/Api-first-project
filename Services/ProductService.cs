using Entity;
using Repository;

namespace Service
{
    public class ProductService : IProductService
    {
        private const int FirstPage = 1;
        private const int MinPageSize = 1;

        private readonly IProductRepository repository;
        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }

        // Returns null when the paging values are invalid.
        public async Task<IEnumerable<Product>?> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {
            bool isPagingValid = position >= FirstPage && skip >= MinPageSize;
            if (!isPagingValid)
                return null;
            return await repository.GetAllProducts(name, minPrice, maxPrice, desc, categoriesId, position, skip);
        }
    }
}
