using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class TransactionsForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<StockTransactionDto> _transactions = new();

        public TransactionsForm() : this(new ApiClient())
        {
        }

        public TransactionsForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
            Load += TransactionsForm_Load;
        }

        private async void TransactionsForm_Load(object? sender, EventArgs e)
        {
            await LoadTransactionsAsync();
        }

        private async Task LoadTransactionsAsync()
        {
            SetBusy(true);
            try
            {
                var transactions = await _apiClient.GetTransactionsAsync();
                _transactions.Clear();
                _transactions.AddRange(transactions);
                RefreshTransactionList();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load transactions", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void txtSearchTransactions_TextChanged(object sender, EventArgs e)
        {
            RefreshTransactionList();
        }

        private void RefreshTransactionList()
        {
            string searchText = txtSearchTransactions.Text.Trim();
            lvTransactions.Items.Clear();

            foreach (StockTransactionDto transaction in _transactions)
            {
                bool matches = string.IsNullOrWhiteSpace(searchText) ||
                    transaction.ProductCode.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    transaction.ProductName.Contains(searchText, StringComparison.OrdinalIgnoreCase);

                if (!matches)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(transaction.TransactionDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add(transaction.TransactionType);
                item.SubItems.Add(transaction.ProductCode);
                item.SubItems.Add(transaction.ProductName);
                item.SubItems.Add(string.IsNullOrWhiteSpace(transaction.SupplierName) ? "-" : transaction.SupplierName);
                item.SubItems.Add(transaction.Quantity.ToString());
                item.SubItems.Add(transaction.Notes);
                item.Tag = transaction;
                lvTransactions.Items.Add(item);
            }
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            txtSearchTransactions.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
