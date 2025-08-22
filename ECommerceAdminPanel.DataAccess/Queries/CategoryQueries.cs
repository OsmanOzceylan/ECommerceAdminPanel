namespace ECommerceAdminPanel.DataAccess.Queries
{
    public static class CategoryQueries
    {
        public const string GetAllCategories = "SELECT CategoryID, CategoryName FROM Categories";
        public const string GetCategoryById = "SELECT * FROM Categories WHERE CategoryID=@CategoryID";
        public const string InsertCategory = "INSERT INTO Categories(CategoryName) VALUES(@CategoryName)";
        public const string UpdateCategory = "UPDATE Categories SET CategoryName=@CategoryName WHERE CategoryID=@CategoryID";
        public const string DeleteCategory = "DELETE FROM Categories WHERE CategoryID=@CategoryID";
    }

}
