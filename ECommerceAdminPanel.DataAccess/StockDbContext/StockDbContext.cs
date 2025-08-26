using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ECommerceAdminPanel.DataAccess
{
    public class StockDbConnection
    {
        private readonly IConfiguration _config;
        private readonly string _connectionString;

        public StockDbConnection(IConfiguration config)
        {
            _config = config;
            _connectionString = _config.GetConnectionString("StockDb");
        }

        public IDbConnection CreateConnection()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}
