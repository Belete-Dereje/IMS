using System.ComponentModel.DataAnnotations;

namespace IMS.API.DTOs.Transactions;

public class StockOutRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? UnitPriceOrCost { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
