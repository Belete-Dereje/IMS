using IMS.API.DTOs.Transactions;

namespace IMS.API.Interfaces;

public interface IStockTransactionService
{
    Task<(StockTransactionResponseDto? Result, string? Error)> StockInAsync(StockInRequestDto dto, int? userId);
    Task<(StockTransactionResponseDto? Result, string? Error)> StockOutAsync(StockOutRequestDto dto, int? userId);
    Task<IReadOnlyList<StockTransactionResponseDto>> GetHistoryAsync(int? productId, string? type, DateTime? from, DateTime? to);
}
