namespace IMS.Desktop.Models
{
    public class StockOutRequestDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal? UnitPriceOrCost { get; set; }
        public string? Notes { get; set; }
    }
}
