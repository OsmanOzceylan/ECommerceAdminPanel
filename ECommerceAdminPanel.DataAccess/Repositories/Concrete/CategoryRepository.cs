using Dapper;
using ECommerceAdminPanel.DataAccess.Queries;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.Entities.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ECommerceAdminPanel.DataAccess.Repositories.Concrete
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IConfiguration _configuration;

        public CategoryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
            => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<Category>(CategoryQueries.GetAllCategories);
            return result.ToList();
        }

        public async Task<Category> GetCategoryByIdAsync(int categoryId)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Category>(CategoryQueries.GetCategoryById, new { CategoryID = categoryId });
        }

        public async Task<bool> InsertCategoryAsync(Category category)
        {
            using var conn = GetConnection();
            var rows = await conn.ExecuteAsync(CategoryQueries.InsertCategory, category);
            return rows > 0;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            using var conn = GetConnection();
            var rows = await conn.ExecuteAsync(CategoryQueries.UpdateCategory, category);
            return rows > 0;
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            using var conn = GetConnection();
            var rows = await conn.ExecuteAsync(CategoryQueries.DeleteCategory, new { CategoryID = categoryId });
            return rows > 0;
        }
    }
}
