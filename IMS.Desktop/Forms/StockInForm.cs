using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class StockInForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<ProductDto> _products = new();
        private readonly List<SupplierDto> _suppliers = new();

        public StockInForm() : this(new ApiClient())
        {
        }

        public StockInForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private async void StockInForm_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            SetBusy(true);
            try
            {
                Task<List<ProductDto>> productsTask = _apiClient.GetProductsAsync();
                Task<List<SupplierDto>> suppliersTask = _apiClient.GetSuppliersAsync();
                await Task.WhenAll(productsTask, suppliersTask);

                _products.Clear();
                _products.AddRange(await productsTask);

                _suppliers.Clear();
                _suppliers.AddRange(await suppliersTask);

                cmbProduct.DataSource = null;
                cmbProduct.DisplayMember = nameof(ProductDto.ProductName);
                cmbProduct.ValueMember = nameof(ProductDto.Id);
                cmbProduct.DataSource = _products;
                cmbProduct.SelectedIndex = _products.Count > 0 ? 0 : -1;

                cmbSupplier.DataSource = null;
                cmbSupplier.DisplayMember = nameof(SupplierDto.SupplierName);
                cmbSupplier.ValueMember = nameof(SupplierDto.Id);
                cmbSupplier.DataSource = _suppliers;
                cmbSupplier.SelectedIndex = _suppliers.Count > 0 ? 0 : -1;

                UpdateBuyingPriceFromProduct();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load products and suppliers", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBuyingPriceFromProduct();
        }

        private void UpdateBuyingPriceFromProduct()
        {
            if (cmbProduct.SelectedItem is ProductDto product)
            {
                numBuyingPrice.Value = product.PurchaseCost;
            }
        }

        private async void btnStockIn_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not ProductDto product)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (cmbSupplier.SelectedItem is not SupplierDto supplier)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            int quantityToAdd = (int)numQuantity.Value;
            if (quantityToAdd <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            if (numBuyingPrice.Value > product.SellingPrice)
            {
                MessageBox.Show("Buying price cannot be greater than selling price.");
                return;
            }

            SetBusy(true);
            try
            {
                var request = new StockInRequestDto
                {
                    ProductId = product.Id,
                    SupplierId = supplier.Id,
                    Quantity = quantityToAdd,
                    BuyingPrice = numBuyingPrice.Value,
                    Notes = txtNotes.Text.Trim()
                };

                await _apiClient.StockInAsync(request);

                MessageBox.Show("Stock received successfully!", "Success");
                numQuantity.Value = 1;
                txtNotes.Clear();
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("record the stock-in transaction", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            btnStockIn.Enabled = !busy;
            cmbProduct.Enabled = !busy;
            cmbSupplier.Enabled = !busy;
            numQuantity.Enabled = !busy;
            numBuyingPrice.Enabled = !busy;
            txtNotes.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
