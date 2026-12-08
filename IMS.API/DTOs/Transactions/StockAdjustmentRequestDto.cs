using System.ComponentModel.DataAnnotations;

namespace IMS.API.DTOs.Transactions;

public class StockAdjustmentRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    // Signed change: positive adds stock; negative removes stock.
    [Range(-2147483647, 2147483647)]
    public int QuantityChange { get; set; }

    [Required, StringLength(500, MinimumLength = 1)]
    public string Reason { get; set; } = string.Empty;
}
