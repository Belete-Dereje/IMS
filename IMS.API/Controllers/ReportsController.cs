using IMS.API.DTOs.Reports;
using IMS.API.DTOs.Transactions;
using IMS.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard()
    {
        var result = await _reportService.GetDashboardSummaryAsync();
        return Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<LowStockItemDto>>> GetLowStock()
    {
        var result = await _reportService.GetLowStockItemsAsync();
        return Ok(result);
    }

    [HttpGet("valuation")]
    public async Task<ActionResult<IReadOnlyList<ValuationItemDto>>> GetValuation()
    {
        var result = await _reportService.GetInventoryValuationAsync();
        return Ok(result);
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<IReadOnlyList<StockTransactionResponseDto>>>
        GetTransactions([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return BadRequest("The 'from' date cannot be later than the 'to' date.");
        }

        var result = await _reportService.GetTransactionsReportAsync(from, to);
        return Ok(result);
    }
}
