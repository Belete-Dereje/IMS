using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class DashboardForm : Form
    {
        private readonly ApiClient _apiClient;
        public bool IsLogout { get; private set; }

        public DashboardForm() : this(new ApiClient())
        {
        }

        public DashboardForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;

            if (_apiClient.CurrentUser != null)
            {
                Text = $"Inventory Management System - {_apiClient.CurrentUser.FullName} ({_apiClient.CurrentUser.Role})";
            }

            pnlPageHost.Visible = false;
            pnlPageHost.SendToBack();
            Load += DashboardForm_Load;
        }

        private async void DashboardForm_Load(object? sender, EventArgs e)
        {
            await RefreshDashboardAsync();
        }

        private void lvLowStockProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowPage(new ProductsForm(_apiClient));
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ShowPage(new CatagoriesForm(_apiClient));
        }

        private async void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlPageHost.Visible = false;
            pnlPageHost.SendToBack();
            await RefreshDashboardAsync();
        }

        private void ShowPage(Form page)
        {
            foreach (Control existing in pnlPageHost.Controls)
            {
                existing.Dispose();
            }
            pnlPageHost.Controls.Clear();

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            page.AutoScroll = true;

            pnlPageHost.Controls.Add(page);

            page.FormClosed += async (s, args) =>
            {
                pnlPageHost.Visible = false;
                pnlPageHost.SendToBack();
                await RefreshDashboardAsync();
            };

            pnlPageHost.Visible = true;
            pnlPageHost.BringToFront();
            page.Show();
        }

        private async Task RefreshDashboardAsync()
        {
            try
            {
                Task<List<ProductDto>> productsTask = _apiClient.GetProductsAsync();
                Task<List<StockTransactionDto>> transactionsTask = _apiClient.GetTransactionsAsync();
                await Task.WhenAll(productsTask, transactionsTask);

                var products = await productsTask;
                var transactions = await transactionsTask;

                lblProductsCount.Text = products.Count.ToString();

                int categoryCount = products
                    .Select(p => p.CategoryName)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();
                lblCategoriesCount.Text = categoryCount.ToString();

                DateTime todayLocal = DateTime.Today;
                int todayTransactions = transactions.Count(t => t.TransactionDate.ToLocalTime().Date == todayLocal);
                lblTransactionsCount.Text = todayTransactions.ToString();

                lvLowStockProducts.Items.Clear();
                int lowStockCount = 0;
                foreach (ProductDto product in products)
                {
                    if (product.Quantity <= product.MinimumStock)
                    {
                        lowStockCount++;
                        ListViewItem item = new ListViewItem(product.ProductCode);
                        item.SubItems.Add(product.ProductName);
                        item.SubItems.Add(product.Quantity.ToString());
                        item.SubItems.Add(product.MinimumStock.ToString());
                        lvLowStockProducts.Items.Add(item);
                    }
                }

                lblLowStockCount.Text = lowStockCount.ToString();
                lblLowStockStatus.Text = lowStockCount == 0
                    ? "No low-stock products found."
                    : lowStockCount + " product(s) need restocking.";
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("refresh the dashboard", ex);
            }
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            ShowPage(new StockInForm(_apiClient));
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            ShowPage(new SuppliersForm(_apiClient));
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            ShowPage(new StockOutForm(_apiClient));
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            ShowPage(new TransactionsForm(_apiClient));
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ShowPage(new ReportsForm(_apiClient));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _apiClient.Logout();
            IsLogout = true;
            Close();
        }
    }
}
