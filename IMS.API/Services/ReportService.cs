using IMS.API.DTOs.Reports;
using IMS.API.DTOs.Transactions;
using IMS.API.Interfaces;
using IMS.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace IMS.API.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        return new DashboardSummaryDto
        {
            TotalProducts = await _db.Products.CountAsync(p => p.IsActive),
            TotalCategories = await _db.Categories.CountAsync(c => c.IsActive),

            LowStockProducts = await _db.Products.CountAsync(
                p => p.IsActive && p.Quantity <= p.MinimumStock),

            TodayTransactions = await _db.StockTransactions.CountAsync(
                t => t.TransactionDate >= today &&
                     t.TransactionDate < tomorrow)
        };
    }

    public async Task<IReadOnlyList<LowStockItemDto>> GetLowStockItemsAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive && p.Quantity <= p.MinimumStock)
            .OrderBy(p => p.Quantity)
            .Select(p => new LowStockItemDto
            {
                ProductId = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                Quantity = p.Quantity,
                MinimumStock = p.MinimumStock,
                Unit = p.Unit
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ValuationItemDto>> GetInventoryValuationAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProductName)
            .Select(p => new ValuationItemDto
            {
                ProductId = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                Quantity = p.Quantity,
                PurchaseCost = p.PurchaseCost,
                TotalValue = p.Quantity * p.PurchaseCost
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StockTransactionResponseDto>>
        GetTransactionsReportAsync(DateTime? from, DateTime? to)
    {
        var query = _db.StockTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .Include(t => t.Supplier)
            .Include(t => t.CreatedByUser)
            .AsQueryable();

        if (from.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= from.Value);
        }

        if (to.HasValue)
        {
            if (to.Value.TimeOfDay == TimeSpan.Zero)
            {
                var nextDay = to.Value.Date.AddDays(1);
                query = query.Where(t => t.TransactionDate < nextDay);
            }
            else
            {
                query = query.Where(t => t.TransactionDate <= to.Value);
            }
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return transactions.Select(t => new StockTransactionResponseDto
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
        }).ToList();
    }
}
