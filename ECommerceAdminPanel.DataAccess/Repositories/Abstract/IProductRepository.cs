using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.DataAccess.Repositories.Abstract
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int productId);
        Task<bool> AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int productId);
    }
}
