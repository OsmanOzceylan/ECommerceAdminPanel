using ECommerceAdminPanel.Business.Services.Abstract;
using ECommerceAdminPanel.Core.Models.Request;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.Business.Services.Concrete
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _repo.GetAllProductsAsync();
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            return await _repo.GetProductByIdAsync(productId);
        }

        public async Task<bool> AddProductAsync(ProductRequestModel model)
        {
            var entity = new Product
            {
                ProductName = model.ProductName,
                CategoryID = model.CategoryID,
                UnitPrice = model.UnitPrice,
                UnitsInStock = model.UnitsInStock,
                ImageUrl = model.ImageUrl
            };

            return await _repo.AddProductAsync(entity);
        }

        public async Task<bool> UpdateProductAsync(int id, ProductRequestModel model)
        {
            var entity = await _repo.GetProductByIdAsync(id);
            if (entity == null) return false;

            entity.ProductName = model.ProductName;
            entity.CategoryID = model.CategoryID;
            entity.UnitPrice = model.UnitPrice;
            entity.UnitsInStock = model.UnitsInStock;
            entity.ImageUrl = model.ImageUrl;

            return await _repo.UpdateProductAsync(entity);
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            return await _repo.DeleteProductAsync(productId);
        }
    }
}
