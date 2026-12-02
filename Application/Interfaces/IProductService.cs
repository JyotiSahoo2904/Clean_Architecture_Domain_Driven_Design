using Domain.Entities;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts();

        Task<Product> GetByIdAsync(int id);
    }
}
