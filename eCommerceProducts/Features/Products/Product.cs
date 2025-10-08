namespace eCommerceProducts.Features.Products
{
    public class Product
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public double? UnitPrice { get; set; }

        public int? QuantityInStock { get; set; }
    }
}
