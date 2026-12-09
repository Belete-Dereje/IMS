namespace IMS.Desktop.Models
{
    public class StockTransactionDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPriceOrCost { get; set; }
        public decimal Profit { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByUsername { get; set; }
    }
}
