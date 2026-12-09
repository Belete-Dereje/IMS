using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class StockOutForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<ProductDto> _products = new();

        public StockOutForm() : this(new ApiClient())
        {
        }

        public StockOutForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
            Load += StockOutForm_Load;
        }

        private async void StockOutForm_Load(object? sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            SetBusy(true);
            try
            {
                var products = await _apiClient.GetProductsAsync();
                _products.Clear();
                _products.AddRange(products);

                cmbProduct.DataSource = null;
                cmbProduct.DisplayMember = nameof(ProductDto.ProductName);
                cmbProduct.ValueMember = nameof(ProductDto.Id);
                cmbProduct.DataSource = _products.ToList();
                cmbProduct.SelectedIndex = _products.Count > 0 ? 0 : -1;

                if (_products.Count == 0)
                {
                    MessageBox.Show("No products found. Please add a product first.", "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load products", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btnStockOut_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not ProductDto product)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            int quantityToRemove = (int)numQuantity.Value;
            if (quantityToRemove <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            if (quantityToRemove > product.Quantity)
            {
                MessageBox.Show("Not enough stock available. Current quantity: " + product.Quantity);
                return;
            }

            SetBusy(true);
            try
            {
                var request = new StockOutRequestDto
                {
                    ProductId = product.Id,
                    Quantity = quantityToRemove,
                    Notes = txtNotes.Text.Trim()
                };

                await _apiClient.StockOutAsync(request);

                MessageBox.Show("Stock removed successfully!", "Success");
                numQuantity.Value = 1;
                txtNotes.Clear();
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("record the stock-out transaction", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            btnStockOut.Enabled = !busy;
            cmbProduct.Enabled = !busy;
            numQuantity.Enabled = !busy;
            txtNotes.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
