namespace IMS.API.DTOs.Reports;

public class DashboardSummaryDto
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int LowStockProducts { get; set; }
    public int TodayTransactions { get; set; }
}
