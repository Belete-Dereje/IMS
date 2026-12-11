using IMS.API.DTOs.Reports;

namespace IMS.API.Interfaces;

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();

    Task<IReadOnlyList<LowStockItemDto>> GetLowStockItemsAsync();

    Task<IReadOnlyList<ValuationItemDto>> GetInventoryValuationAsync();

    Task<IReadOnlyList<IMS.API.DTOs.Transactions.StockTransactionResponseDto>>
        GetTransactionsReportAsync(DateTime? from, DateTime? to);
}
