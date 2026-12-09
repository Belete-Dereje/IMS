using System.Security.Claims;
using IMS.API.DTOs.Transactions;
using IMS.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly IStockTransactionService _service;

    public TransactionsController(IStockTransactionService service) => _service = service;

    [HttpPost("stock-in")]
    public async Task<ActionResult<StockTransactionResponseDto>> StockIn(StockInRequestDto dto)
    {
        var (result, error) = await _service.StockInAsync(dto, CurrentUserId());
        return result is null ? BadRequest(new { message = error }) : Ok(result);
    }

    [HttpPost("stock-out")]
    public async Task<ActionResult<StockTransactionResponseDto>> StockOut(StockOutRequestDto dto)
    {
        var (result, error) = await _service.StockOutAsync(dto, CurrentUserId());
        if (result is not null) return Ok(result);
        return error?.StartsWith("Insufficient stock", StringComparison.OrdinalIgnoreCase) == true
            ? Conflict(new { message = error })
            : BadRequest(new { message = error });
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StockTransactionResponseDto>>> History(
        [FromQuery] int? productId,
        [FromQuery] string? type,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        if (productId <= 0)
            return BadRequest(new { message = "productId must be greater than zero." });
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return BadRequest(new { message = "'from' must be earlier than or equal to 'to'." });

        var normalizedType = NormalizeType(type);
        if (!string.IsNullOrWhiteSpace(type) && normalizedType is null)
            return BadRequest(new { message = "type must be Stock In or Stock Out." });

        var rows = await _service.GetHistoryAsync(productId, normalizedType, from, to);
        return Ok(rows);
    }

    private static string? NormalizeType(string? type)
    {
        if (string.IsNullOrWhiteSpace(type)) return null;
        return type.Replace(" ", "").Trim().ToLowerInvariant() switch
        {
            "stockin" => "Stock In",
            "stockout" => "Stock Out",
            _ => null
        };
    }

    private int? CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
