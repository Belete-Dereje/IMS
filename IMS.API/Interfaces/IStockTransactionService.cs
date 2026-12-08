using IMS.API.DTOs.Transactions;

namespace IMS.API.Interfaces;

public interface IStockTransactionService
{
    Task<(StockTransactionResponseDto? Result, string? Error)> StockInAsync(StockMovementRequestDto dto, int? userId);
    Task<(StockTransactionResponseDto? Result, string? Error)> StockOutAsync(StockMovementRequestDto dto, int? userId);
    Task<(StockTransactionResponseDto? Result, string? Error)> AdjustAsync(StockAdjustmentRequestDto dto, int? userId);
    Task<IReadOnlyList<StockTransactionResponseDto>> GetHistoryAsync(int? productId, string? type, DateTime? from, DateTime? to);
}
