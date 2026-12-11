using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class ReportsForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<ProductDto> _products = new();
        private DashboardSummaryDto? _summary;
        private List<LowStockItemDto> _lowStockItems = new();
        private List<ValuationItemDto> _valuationItems = new();
        private List<StockTransactionDto> _transactions = new();

        public ReportsForm() : this(new ApiClient())
        {
        }

        public ReportsForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
            Load += ReportsForm_Load;
        }

        private async void ReportsForm_Load(object? sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            if (cmbReportType.SelectedIndex < 0)
            {
                cmbReportType.SelectedIndex = 4;
            }
            await LoadDataAndGenerateAsync();
        }

        private async Task LoadDataAndGenerateAsync()
        {
            SetBusy(true);
            try
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;

                if (cmbReportType.SelectedIndex >= 2 && from > to)
                {
                    ValidateDateRange();
                    return;
                }

                Task<List<ProductDto>> productsTask =
                    _apiClient.GetProductsAsync();

                Task<DashboardSummaryDto> summaryTask =
                    _apiClient.GetDashboardSummaryAsync();

                Task<List<LowStockItemDto>> lowStockTask =
                    _apiClient.GetLowStockItemsAsync();

                Task<List<ValuationItemDto>> valuationTask =
                    _apiClient.GetValuationAsync();

                Task<List<StockTransactionDto>> transactionsTask =
                    _apiClient.GetTransactionsReportAsync(from, to);

                await Task.WhenAll(
                    productsTask,
                    summaryTask,
                    lowStockTask,
                    valuationTask,
                    transactionsTask);

                _products.Clear();
                _products.AddRange(await productsTask);

                _summary = await summaryTask;
                _lowStockItems = await lowStockTask;
                _valuationItems = await valuationTask;

                _transactions.Clear();
                _transactions.AddRange(await transactionsTask);

                GenerateReport();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load report data", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            await LoadDataAndGenerateAsync();
        }

        private async void btnClearFilters_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            cmbReportType.SelectedIndex = 4;
            await LoadDataAndGenerateAsync();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private bool ValidateDateRange()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The From date cannot be after the To date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void GenerateReport()
        {
            if (_products.Count == 0 && _transactions.Count == 0 && !IsHandleCreated)
            {
                return;
            }

            UpdateSummary();
            lvReport.Items.Clear();

            if (cmbReportType.SelectedIndex <= 1)
            {
                GenerateStockStatusReport();
            }
            else
            {
                if (!ValidateDateRange())
                {
                    lblReportStatus.Text = "Invalid date range.";
                    return;
                }

                GenerateTransactionReport();
            }

            lblReportStatus.Text = "Showing " + lvReport.Items.Count + " record(s).";
            if (cmbReportType.SelectedIndex <= 1)
            {
                lblReportStatus.Text += " Date filters apply to transaction reports only.";
            }
        }

        private void UpdateSummary()
        {
            decimal totalStockValue = _valuationItems.Sum(item => item.TotalValue);

            lblTotalProductsValue.Text =
                (_summary?.TotalProducts ?? _products.Count).ToString();

            lblTotalStockValue.Text =
                totalStockValue.ToString("0.00");

            lblLowStockValue.Text =
                (_summary?.LowStockProducts ?? _lowStockItems.Count).ToString();

            lblTransactionsValue.Text =
                _transactions.Count.ToString();
        }
        private void GenerateStockStatusReport()
        {
            SetReportColumns(
                new string[]
                {
                    "Product Code",
                    "Product Name",
                    "Category",
                    "Quantity",
                    "Unit",
                    "Minimum Stock",
                    "Status"
                },
                new int[] { 120, 200, 140, 100, 90, 120, 120 });

            bool lowStockOnly = cmbReportType.SelectedIndex == 1;

            if (lowStockOnly)
            {
                foreach (LowStockItemDto product in _lowStockItems)
                {
                    ListViewItem item = new ListViewItem(product.ProductCode);
                    item.SubItems.Add(product.ProductName);
                    item.SubItems.Add(product.CategoryName);
                    item.SubItems.Add(product.Quantity.ToString());
                    item.SubItems.Add(product.Unit);
                    item.SubItems.Add(product.MinimumStock.ToString());
                    item.SubItems.Add("Low Stock");
                    lvReport.Items.Add(item);
                }

                return;
            }

            foreach (ProductDto product in _products)
            {
                bool isLowStock = product.Quantity <= product.MinimumStock;

                ListViewItem item = new ListViewItem(product.ProductCode);
                item.SubItems.Add(product.ProductName);
                item.SubItems.Add(product.CategoryName);
                item.SubItems.Add(product.Quantity.ToString());
                item.SubItems.Add(product.Unit);
                item.SubItems.Add(product.MinimumStock.ToString());
                item.SubItems.Add(isLowStock ? "Low Stock" : "In Stock");
                lvReport.Items.Add(item);
            }
        }
        private void GenerateTransactionReport()
        {
            bool stockInOnly = cmbReportType.SelectedIndex == 2;
            bool stockOutOnly = cmbReportType.SelectedIndex == 3;


            if (stockInOnly)
            {
                SetReportColumns(
                    new string[]
                    {
                        "Date",
                        "Product Code",
                        "Product Name",
                        "Supplier",
                        "Quantity",
                        "Notes"
                    },
                    new int[] { 140, 130, 190, 160, 100, 200 });
            }
            else if (stockOutOnly)
            {
                SetReportColumns(
                    new string[]
                    {
                        "Date",
                        "Product Code",
                        "Product Name",
                        "Quantity",
                        "Profit",
                        "Notes"
                    },
                    new int[] { 130, 120, 200, 90, 110, 280 });
            }
            else
            {
                SetReportColumns(
                    new string[]
                    {
                        "Date",
                        "Transaction Type",
                        "Product Code",
                        "Product Name",
                        "Supplier",
                        "Quantity",
                        "Profit",
                        "Notes"
                    },
                    new int[] { 120, 110, 100, 150, 110, 80, 100, 160 });
            }

            foreach (StockTransactionDto transaction in _transactions)
            {
                DateTime localDate = transaction.TransactionDate.ToLocalTime();
                if (stockInOnly && !string.Equals(transaction.TransactionType, "Stock In", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (stockOutOnly && !string.Equals(transaction.TransactionType, "Stock Out", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(localDate.ToString("yyyy-MM-dd HH:mm"));

                if (stockInOnly)
                {
                    item.SubItems.Add(transaction.ProductCode);
                    item.SubItems.Add(transaction.ProductName);
                    item.SubItems.Add(GetSupplierName(transaction));
                    item.SubItems.Add(transaction.Quantity.ToString());
                    item.SubItems.Add(transaction.Notes);
                }
                else if (stockOutOnly)
                {
                    item.SubItems.Add(transaction.ProductCode);
                    item.SubItems.Add(transaction.ProductName);
                    item.SubItems.Add(transaction.Quantity.ToString());
                    item.SubItems.Add(transaction.Profit.ToString("0.00"));
                    item.SubItems.Add(transaction.Notes);
                }
                else
                {
                    item.SubItems.Add(transaction.TransactionType);
                    item.SubItems.Add(transaction.ProductCode);
                    item.SubItems.Add(transaction.ProductName);
                    item.SubItems.Add(GetSupplierName(transaction));
                    item.SubItems.Add(transaction.Quantity.ToString());
                    item.SubItems.Add(string.Equals(transaction.TransactionType, "Stock Out", StringComparison.OrdinalIgnoreCase)
                        ? transaction.Profit.ToString("0.00")
                        : "-");
                    item.SubItems.Add(transaction.Notes);
                }

                lvReport.Items.Add(item);
            }
        }

        private void SetReportColumns(string[] headers, int[] widths)
        {
            lvReport.Columns.Clear();
            for (int index = 0; index < headers.Length; index++)
            {
                lvReport.Columns.Add(headers[index], widths[index]);
            }
        }

        private static string GetSupplierName(StockTransactionDto transaction)
        {
            return string.IsNullOrWhiteSpace(transaction.SupplierName) ? "-" : transaction.SupplierName;
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            cmbReportType.Enabled = !busy;
            dtpFrom.Enabled = !busy;
            dtpTo.Enabled = !busy;
            btnGenerateReport.Enabled = !busy;
            btnClearFilters.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}






