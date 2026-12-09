using IMS.API.DTOs.Transactions;
using IMS.API.Interfaces;
using IMS.Data.Context;
using IMS.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMS.API.Services;

public class StockTransactionService : IStockTransactionService
{
    private const string TypeStockIn = "Stock In";
    private const string TypeStockOut = "Stock Out";

    private readonly AppDbContext _db;

    public StockTransactionService(AppDbContext db) => _db = db;

    public Task<(StockTransactionResponseDto? Result, string? Error)> StockInAsync(StockInRequestDto dto, int? userId) =>
        MoveStockAsync(dto.ProductId, dto.Quantity, dto.SupplierId, dto.BuyingPrice, dto.Notes, userId, TypeStockIn);

    public Task<(StockTransactionResponseDto? Result, string? Error)> StockOutAsync(StockOutRequestDto dto, int? userId) =>
        MoveStockAsync(dto.ProductId, dto.Quantity, null, dto.UnitPriceOrCost, dto.Notes, userId, TypeStockOut);

    private async Task<(StockTransactionResponseDto? Result, string? Error)> MoveStockAsync(
        int productId, int quantity, int? supplierId, decimal? unitPriceOrCost, string? notes, int? userId, string type)
    {
        if (quantity <= 0)
            return (null, "Quantity must be greater than zero.");

        await using var dbTransaction = await _db.Database.BeginTransactionAsync();

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);

        if (product is null)
            return (null, "Product was not found or is inactive.");

        if (type == TypeStockOut && product.Quantity < quantity)
            return (null, $"Insufficient stock. Available: {product.Quantity}, requested: {quantity}.");

        if (type == TypeStockIn && (long)product.Quantity + quantity > int.MaxValue)
            return (null, "Resulting stock quantity exceeds the supported maximum.");

        if (supplierId.HasValue &&
            !await _db.Suppliers.AnyAsync(s => s.Id == supplierId.Value && s.IsActive))
            return (null, "Supplier was not found or is inactive.");

        decimal effectivePurchaseCost = (type == TypeStockIn && unitPriceOrCost.HasValue)
            ? unitPriceOrCost.Value
            : product.PurchaseCost;

        if (product.SellingPrice < effectivePurchaseCost)
        {
            return (null, "Selling price cannot be less than buying price.");
        }

        if (type == TypeStockIn && unitPriceOrCost.HasValue)
        {
            product.PurchaseCost = unitPriceOrCost.Value;
        }

        product.Quantity = type == TypeStockIn
            ? product.Quantity + quantity
            : product.Quantity - quantity;

        decimal unitValue = type == TypeStockIn
            ? (unitPriceOrCost ?? product.PurchaseCost)
            : product.SellingPrice;

        var entity = new StockTransaction
        {
            ProductId = product.Id,
            SupplierId = type == TypeStockIn ? supplierId : null,
            TransactionType = type,
            Quantity = quantity,
            UnitPriceOrCost = unitValue,
            Profit = type == TypeStockOut
                ? (unitValue - product.PurchaseCost) * quantity
                : 0m,
            Notes = notes?.Trim() ?? string.Empty,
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
        {
            string trimmed = type.Trim();
            string compact = trimmed.Replace(" ", "");
            query = query.Where(t => t.TransactionType == trimmed || t.TransactionType == compact);
        }

        if (from.HasValue)
            query = query.Where(t => t.TransactionDate >= from.Value);

        if (to.HasValue)
        {
            if (to.Value.TimeOfDay == TimeSpan.Zero)
            {
                DateTime nextDay = to.Value.Date.AddDays(1);
                query = query.Where(t => t.TransactionDate < nextDay);
            }
            else
            {
                query = query.Where(t => t.TransactionDate <= to.Value);
            }
        }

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
