namespace IMS.Desktop.Models
{
    public class ValuationItemDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal TotalValue { get; set; }
    }
}
