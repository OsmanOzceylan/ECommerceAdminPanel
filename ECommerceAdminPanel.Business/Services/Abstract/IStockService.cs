using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.Business.Services.Abstract
{
    public interface IStockService
    {
        Task<IEnumerable<ProductStock>> GetAllStocksAsync();
        Task<IEnumerable<ProductStock>> GetAllStocksWithProductNamesAsync();
        Task<ProductStock> GetStockByIdAsync(int stockId);
        Task AddStockAsync(ProductStock stock);
        Task UpdateStockAsync(ProductStock stock);
        Task SoftDeleteStockAsync(int stockId, int deletedUserId);

        // Hangfire için enqueue
        Task NotifyStockChangeAsync(int stockId, int newQuantity);

        // Recurring job için
        Task UpdateAllStocksAsync();
    }
}
