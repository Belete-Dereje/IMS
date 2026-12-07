namespace IMS.Desktop.Models
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int? SupplierId { get; set; }
        public string SupplierCode { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;
        public decimal PurchaseCost { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; }
        public int MinimumStock { get; set; }
    }

    public class SaveProductDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int? SupplierId { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal PurchaseCost { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; }
        public int MinimumStock { get; set; }
    }
}
