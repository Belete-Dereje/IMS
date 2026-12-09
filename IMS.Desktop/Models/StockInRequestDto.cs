namespace IMS.Desktop.Models
{
    public class StockInRequestDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int? SupplierId { get; set; }
        public decimal? BuyingPrice { get; set; }
        public string? Notes { get; set; }
    }
}
