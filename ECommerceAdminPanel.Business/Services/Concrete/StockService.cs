using ECommerceAdminPanel.Business.Services.Abstract;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.Business.Services.Concrete
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepo;
        private readonly IProductRepository _productRepo;

        public StockService(IStockRepository stockRepo, IProductRepository productRepo)
        {
            _stockRepo = stockRepo;
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<ProductStock>> GetAllStocksAsync()
        {
            return await _stockRepo.GetAllAsync();
        }

        public async Task<IEnumerable<ProductStock>> GetAllStocksWithProductNamesAsync()
        {
            var stocks = await _stockRepo.GetAllAsync();
            var products = await _productRepo.GetAllProductsAsync();

            foreach (var stock in stocks)
            {
                var product = products.FirstOrDefault(p => p.ProductID == stock.ProductID);
                if (product != null) stock.ProductName = product.ProductName;
            }

            return stocks;
        }

        public async Task<ProductStock> GetStockByIdAsync(int stockId)
        {
            return await _stockRepo.GetByIdAsync(stockId);
        }

        public async Task AddStockAsync(ProductStock stock)
        {
            if (stock.Price > 0)
                await _stockRepo.AddAsync(stock);
        }

        public async Task UpdateStockAsync(ProductStock stock)
        {
            await _stockRepo.UpdateAsync(stock);
        }

        public async Task SoftDeleteStockAsync(int stockId, int deletedUserId)
        {
            await _stockRepo.SoftDeleteAsync(stockId, deletedUserId);
        }

        public async Task NotifyStockChangeAsync(int stockId, int newQuantity)
        {
            var stock = await _stockRepo.GetByIdAsync(stockId);
            if (stock != null)
            {
                stock.Quantity = newQuantity;
                await _stockRepo.UpdateAsync(stock);
            }
        }


        public async Task UpdateAllStocksAsync()
        {
            var products = await _productRepo.GetAllProductsAsync();
            foreach (var product in products)
            {
                var stock = await _stockRepo.GetByIdAsync(product.ProductID);
                if (stock != null)
                {
                    stock.Quantity = 100; // Tüm ürünler için örnek yeni stok
                    await _stockRepo.UpdateAsync(stock);
                }
            }
        }
    }
}
