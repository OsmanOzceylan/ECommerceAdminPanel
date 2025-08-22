namespace ECommerceAdminPanel.Core.Models.Response
{
    public class ProductResponseModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public string ImageUrl { get; set; }
    }
}
