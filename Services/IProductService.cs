using Entity;

namespace Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>?> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8);
    }
}
