namespace ECommerceAdminPanel.Core.Models.Request
{
    public class ProductRequestModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public string ImageUrl { get; set; }
    }
}
