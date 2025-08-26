namespace ECommerceAdminPanel.DataAccess.Queries
{
    public static class StockQueries
    {
        public const string GetAll = @"SELECT * FROM ProductStock WHERE IsDeleted = 0";

        public const string GetById = @"SELECT * FROM ProductStock WHERE StockID = @StockID AND IsDeleted = 0";

        public const string Insert = @"
            INSERT INTO ProductStock 
                (ProductID, Price, Quantity)
            VALUES 
                (@ProductID, @Price, @Quantity)";

        public const string Update = @"
            UPDATE ProductStock SET
                Price = @Price,
                Quantity = @Quantity,
                ModifiedTime = @ModifiedTime,
                ModifiedUserId = @ModifiedUserId,
                IsActive = @IsActive
            WHERE StockID = @StockID AND IsDeleted = 0";

        public const string SoftDelete = @"
            UPDATE ProductStock SET
                IsDeleted = 1,
                DeletedTime = GETDATE(),
                DeletedUserId = @DeletedUserId
            WHERE StockID = @StockID";
    }
}
