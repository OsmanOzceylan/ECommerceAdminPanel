namespace ECommerceAdminPanel.DataAccess.Queries
{
    public static class ProductQueries
    {
        public const string GetAll = @"
        SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName, p.UnitPrice, p.UnitsInStock, p.ImageUrl 
        FROM Products p 
        INNER JOIN Categories c ON p.CategoryID = c.CategoryID";

        public const string GetById = "SELECT * FROM Products WHERE ProductID=@ProductID";
        public const string Insert = "INSERT INTO Products(ProductName, CategoryID, UnitPrice, UnitsInStock, ImageUrl) VALUES(@ProductName, @CategoryID, @UnitPrice, @UnitsInStock, @ImageUrl)";
        public const string Update = "UPDATE Products SET ProductName=@ProductName, CategoryID=@CategoryID, UnitPrice=@UnitPrice, UnitsInStock=@UnitsInStock, ImageUrl=@ImageUrl WHERE ProductID=@ProductID";
        public const string Delete = "DELETE FROM Products WHERE ProductID=@ProductID";
    }

}
