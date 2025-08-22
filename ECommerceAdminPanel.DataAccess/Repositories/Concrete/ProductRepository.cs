using Dapper;
using ECommerceAdminPanel.DataAccess.Queries;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.Entities.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class ProductRepository : IProductRepository
{
    private readonly IConfiguration _configuration;
    public ProductRepository(IConfiguration configuration) => _configuration = configuration;

    private SqlConnection GetConnection() => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

    public async Task<List<Product>> GetAllProductsAsync()
    {
        using var conn = GetConnection();
        var result = await conn.QueryAsync<Product>(ProductQueries.GetAll);
        return result.ToList();
    }

    public async Task<Product> GetProductByIdAsync(int productId)
    {
        using var conn = GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Product>(ProductQueries.GetById, new { ProductID = productId });
    }

    public async Task<bool> AddProductAsync(Product product)
    {
        using var conn = GetConnection();
        var rows = await conn.ExecuteAsync(ProductQueries.Insert, product);
        return rows > 0;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        using var conn = GetConnection();
        var rows = await conn.ExecuteAsync(ProductQueries.Update, product);
        return rows > 0;
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        using var conn = GetConnection();
        var rows = await conn.ExecuteAsync(ProductQueries.Delete, new { ProductID = productId });
        return rows > 0;
    }
}
