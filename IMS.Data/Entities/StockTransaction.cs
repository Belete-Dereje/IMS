namespace IMS.Data.Entities
{
    public class StockTransaction
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public string TransactionType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPriceOrCost { get; set; }
        public decimal Profit { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
