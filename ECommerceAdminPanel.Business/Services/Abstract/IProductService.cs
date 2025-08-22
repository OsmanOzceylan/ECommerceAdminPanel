using ECommerceAdminPanel.Entities.Models;
using ECommerceAdminPanel.Core.Models.Request;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.Business.Services.Abstract
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int productId);

        Task<bool> AddProductAsync(ProductRequestModel model);
        Task<bool> UpdateProductAsync(int id, ProductRequestModel model);
        Task<bool> DeleteProductAsync(int productId);
    }
}
