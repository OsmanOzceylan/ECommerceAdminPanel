using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.DataAccess.Repositories.Abstract
{
    public interface IStockRepository
    {
        Task<IEnumerable<ProductStock>> GetAllAsync();
        Task<ProductStock> GetByIdAsync(int stockId);
        Task AddAsync(ProductStock stock);
        Task UpdateAsync(ProductStock stock);
        Task SoftDeleteAsync(int stockId, int deletedUserId);
    }
}
