using IMS.API.DTOs.Transactions;
using IMS.API.Interfaces;
using IMS.Data.Context;
using IMS.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMS.API.Services;

public class StockTransactionService : IStockTransactionService
{
    private readonly AppDbContext _db;

    public StockTransactionService(AppDbContext db) => _db = db;

    public Task<(StockTransactionResponseDto? Result, string? Error)> StockInAsync(StockMovementRequestDto dto, int? userId) =>
        MoveStockAsync(dto, userId, "StockIn");

    public Task<(StockTransactionResponseDto? Result, string? Error)> StockOutAsync(StockMovementRequestDto dto, int? userId) =>
        MoveStockAsync(dto, userId, "StockOut");

    private async Task<(StockTransactionResponseDto? Result, string? Error)> MoveStockAsync(
        StockMovementRequestDto dto, int? userId, string type)
    {
        if (dto.Quantity <= 0)
            return (null, "Quantity must be greater than zero.");

        await using var dbTransaction = await _db.Database.BeginTransactionAsync();

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && p.IsActive);

        if (product is null)
            return (null, "Product was not found or is inactive.");

        if (type == "StockOut" && product.Quantity < dto.Quantity)
            return (null, $"Insufficient stock. Available: {product.Quantity}, requested: {dto.Quantity}.");

        if (dto.SupplierId.HasValue &&
            !await _db.Suppliers.AnyAsync(s => s.Id == dto.SupplierId.Value && s.IsActive))
            return (null, "Supplier was not found or is inactive.");

        product.Quantity = type == "StockIn"
            ? checked(product.Quantity + dto.Quantity)
            : product.Quantity - dto.Quantity;

        decimal unitValue = dto.UnitPriceOrCost ??
            (type == "StockIn" ? product.PurchaseCost : product.SellingPrice);

        var entity = new StockTransaction
        {
            ProductId = product.Id,
            SupplierId = type == "StockIn" ? dto.SupplierId : null,
            TransactionType = type,
            Quantity = dto.Quantity,
            UnitPriceOrCost = unitValue,
            Profit = type == "StockOut"
                ? (product.SellingPrice - product.PurchaseCost) * dto.Quantity
                : 0m,
            Notes = dto.Notes?.Trim() ?? string.Empty,
            TransactionDate = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _db.StockTransactions.Add(entity);
        await _db.SaveChangesAsync();
        await dbTransaction.CommitAsync();

        return (await ToResponseAsync(entity.Id), null);
    }

    public async Task<(StockTransactionResponseDto? Result, string? Error)> AdjustAsync(
        StockAdjustmentRequestDto dto, int? userId)
    {
        if (dto.QuantityChange == 0)
            return (null, "QuantityChange cannot be zero.");

        await using var dbTransaction = await _db.Database.BeginTransactionAsync();

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && p.IsActive);

        if (product is null)
            return (null, "Product was not found or is inactive.");

        long newQuantity = (long)product.Quantity + dto.QuantityChange;
        if (newQuantity < 0)
            return (null, $"Adjustment would make stock negative. Available: {product.Quantity}.");
        if (newQuantity > int.MaxValue)
            return (null, "Adjusted quantity exceeds the supported maximum.");

        product.Quantity = (int)newQuantity;
        var entity = new StockTransaction
        {
            ProductId = product.Id,
            TransactionType = "Adjustment",
            Quantity = dto.QuantityChange,
            UnitPriceOrCost = product.PurchaseCost,
            Profit = 0m,
            Notes = dto.Reason.Trim(),
            TransactionDate = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _db.StockTransactions.Add(entity);
        await _db.SaveChangesAsync();
        await dbTransaction.CommitAsync();

        return (await ToResponseAsync(entity.Id), null);
    }

    public async Task<IReadOnlyList<StockTransactionResponseDto>> GetHistoryAsync(
        int? productId, string? type, DateTime? from, DateTime? to)
    {
        var query = _db.StockTransactions.AsNoTracking()
            .Include(t => t.Product)
            .Include(t => t.Supplier)
            .Include(t => t.CreatedByUser)
            .AsQueryable();

        if (productId.HasValue)
            query = query.Where(t => t.ProductId == productId.Value);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(t => t.TransactionType == type.Trim());

        if (from.HasValue)
            query = query.Where(t => t.TransactionDate >= from.Value);

        if (to.HasValue)
            query = query.Where(t => t.TransactionDate <= to.Value);

        var rows = await query.OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return rows.Select(Map).ToList();
    }

    private async Task<StockTransactionResponseDto> ToResponseAsync(int id)
    {
        var entity = await _db.StockTransactions.AsNoTracking()
            .Include(t => t.Product).Include(t => t.Supplier).Include(t => t.CreatedByUser)
            .SingleAsync(t => t.Id == id);
        return Map(entity);
    }

    private static StockTransactionResponseDto Map(StockTransaction t) => new()
    {
        Id = t.Id,
        ProductId = t.ProductId,
        ProductCode = t.Product?.ProductCode ?? string.Empty,
        ProductName = t.Product?.ProductName ?? string.Empty,
        SupplierId = t.SupplierId,
        SupplierName = t.Supplier?.SupplierName,
        TransactionType = t.TransactionType,
        Quantity = t.Quantity,
        UnitPriceOrCost = t.UnitPriceOrCost,
        Profit = t.Profit,
        Notes = t.Notes,
        TransactionDate = t.TransactionDate,
        CreatedByUserId = t.CreatedByUserId,
        CreatedByUsername = t.CreatedByUser?.Username
    };
}
