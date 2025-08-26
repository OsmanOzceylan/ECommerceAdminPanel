using Dapper;
using ECommerceAdminPanel.DataAccess.Queries;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.DataAccess.Repositories.Concrete
{
    public class StockRepository : IStockRepository
    {
        private readonly StockDbConnection _dbConnection;

        public StockRepository(StockDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<ProductStock>> GetAllAsync()
        {
            using var conn = _dbConnection.CreateConnection();
            return await conn.QueryAsync<ProductStock>(StockQueries.GetAll);
        }

        public async Task<ProductStock> GetByIdAsync(int stockId)
        {
            using var conn = _dbConnection.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<ProductStock>(
                StockQueries.GetById, new { StockID = stockId });
        }

        public async Task AddAsync(ProductStock stock)
        {
            using var conn = _dbConnection.CreateConnection();
            await conn.ExecuteAsync(StockQueries.Insert, stock);
        }

        public async Task UpdateAsync(ProductStock stock)
        {
            using var conn = _dbConnection.CreateConnection();
            await conn.ExecuteAsync(StockQueries.Update, stock);
        }

        public async Task SoftDeleteAsync(int stockId, int deletedUserId)
        {
            using var conn = _dbConnection.CreateConnection();
            await conn.ExecuteAsync(StockQueries.SoftDelete,
                new { StockID = stockId, DeletedUserID = deletedUserId });
        }
    }
}
