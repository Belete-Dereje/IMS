using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class ProductsForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<ProductDto> _products = new();
        private readonly List<CategoryDto> _categories = new();
        private readonly List<SupplierDto> _suppliers = new();
        private ProductDto? _productBeingEdited;

        public ProductsForm() : this(new ApiClient())
        {
        }

        public ProductsForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private async void ProductsForm_Load(object? sender, EventArgs e)
        {
            ApplyRolePermissions();
            await LoadCatalogDataAsync();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _apiClient.IsAdmin;
            bool canEditPrices = isAdmin || _productBeingEdited == null;

            numPurchaseCost.Enabled = canEditPrices;
            numSellingPrice.Enabled = canEditPrices;
            btnDeleteProduct.Enabled = isAdmin;
        }

        private async Task LoadCatalogDataAsync()
        {
            SetBusy(true);

            try
            {
                Task<List<CategoryDto>> categoriesTask = _apiClient.GetCategoriesAsync();
                Task<List<SupplierDto>> suppliersTask = _apiClient.GetSuppliersAsync();
                Task<List<ProductDto>> productsTask = _apiClient.GetProductsAsync();

                await Task.WhenAll(categoriesTask, suppliersTask, productsTask);

                _categories.Clear();
                _categories.AddRange(await categoriesTask);

                _suppliers.Clear();
                _suppliers.AddRange(await suppliersTask);

                _products.Clear();
                _products.AddRange(await productsTask);

                BindCategoryComboBox();
                BindSupplierComboBox();
                RefreshProductList();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load products, categories, and suppliers", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void BindCategoryComboBox()
        {
            cmbCategory.DataSource = null;
            cmbCategory.DisplayMember = nameof(CategoryDto.Name);
            cmbCategory.ValueMember = nameof(CategoryDto.Id);
            cmbCategory.DataSource = _categories;

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = -1;
            }
        }

        private void BindSupplierComboBox()
        {
            cmbSupplier.DataSource = null;
            cmbSupplier.DisplayMember = nameof(SupplierDto.SupplierName);
            cmbSupplier.ValueMember = nameof(SupplierDto.Id);
            cmbSupplier.DataSource = _suppliers;

            if (cmbSupplier.Items.Count > 0)
            {
                cmbSupplier.SelectedIndex = -1;
            }
        }

        private void numPurchaseCost_ValueChanged(object sender, EventArgs e)
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductForm();
        }

        private async void btnAddProduct_Click(object? sender, EventArgs e)
        {
            string code = txtProductCode.Text.Trim();
            string name = txtProductName.Text.Trim();

            if (code == "" || name == "")
            {
                MessageBox.Show("Please enter the Product Code and Product Name.");
                return;
            }

            if (cmbCategory.SelectedItem is not CategoryDto selectedCategory)
            {
                MessageBox.Show("Please select a Category.");
                return;
            }

            if (cmbUnit.SelectedItem is not string unit)
            {
                MessageBox.Show("Please select a Unit.");
                return;
            }

            if (cmbSupplier.SelectedItem is not SupplierDto selectedSupplier)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (numSellingPrice.Value < numPurchaseCost.Value)
            {
                MessageBox.Show("Selling price cannot be less than buying price.");
                return;
            }

            bool codeExists = _products.Any(product =>
                product.Id != _productBeingEdited?.Id &&
                product.ProductCode.Equals(
                    code, StringComparison.OrdinalIgnoreCase));

            if (codeExists)
            {
                MessageBox.Show("This product code already exists.");
                return;
            }

            SetBusy(true);

            try
            {
                var request = new SaveProductDto
                {
                    ProductCode = code,
                    ProductName = name,
                    CategoryId = selectedCategory.Id,
                    SupplierId = selectedSupplier.Id,
                    Unit = unit,
                    PurchaseCost = numPurchaseCost.Value,
                    SellingPrice = numSellingPrice.Value,
                    Quantity = (int)numInitialQuantity.Value,
                    MinimumStock = (int)numMinimumStock.Value
                };

                bool isUpdating = _productBeingEdited != null;

                if (_productBeingEdited == null)
                {
                    ProductDto created = await _apiClient.CreateProductAsync(request);
                    _products.Add(created);
                }
                else
                {
                    ProductDto updated = await _apiClient.UpdateProductAsync(
                        _productBeingEdited.Id,
                        request);

                    int index = _products.FindIndex(
                        product => product.Id == updated.Id);

                    if (index >= 0)
                    {
                        _products[index] = updated;
                    }
                }

                RefreshProductList();

                MessageBox.Show(
                    isUpdating
                        ? "Product updated successfully!"
                        : "Product added successfully!",
                    "Inventory Management System");

                ClearProductForm();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("save the product", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            if (lvProducts.SelectedItems[0].Tag is not ProductDto product)
            {
                MessageBox.Show("Product not found.");
                return;
            }

            txtProductCode.Text = product.ProductCode;
            txtProductName.Text = product.ProductName;

            _productBeingEdited = product;
            btnAddProduct.Text = "Update Product";

            cmbCategory.SelectedValue = product.CategoryId;
            cmbUnit.SelectedItem = product.Unit;

            if (product.SupplierId.HasValue)
            {
                cmbSupplier.SelectedValue = product.SupplierId.Value;
            }
            else
            {
                cmbSupplier.SelectedIndex = -1;
            }

            numPurchaseCost.Value = product.PurchaseCost;
            numSellingPrice.Value = product.SellingPrice;
            numInitialQuantity.Value = product.Quantity;
            numMinimumStock.Value = product.MinimumStock;

            ApplyRolePermissions();
            MessageBox.Show("Product details loaded into the form.");
        }

        private async void btnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (!_apiClient.IsAdmin)
            {
                MessageBox.Show("Only admin can delete products.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lvProducts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            if (lvProducts.SelectedItems[0].Tag is not ProductDto product)
            {
                MessageBox.Show("Product not found.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);

            try
            {
                await _apiClient.DeleteProductAsync(product.Id);

                _products.RemoveAll(item => item.Id == product.Id);

                if (_productBeingEdited?.Id == product.Id)
                {
                    ClearProductForm();
                }

                RefreshProductList();

                MessageBox.Show("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("delete the product", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void txtSearchProducts_TextChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void RefreshProductList()
        {
            string searchText = txtSearchProducts.Text.Trim();

            lvProducts.Items.Clear();

            foreach (ProductDto product in _products)
            {
                if (product.ProductCode.IndexOf(
                        searchText, StringComparison.OrdinalIgnoreCase) < 0 &&
                    product.ProductName.IndexOf(
                        searchText, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(product.ProductCode)
                {
                    Tag = product
                };

                item.SubItems.Add(product.ProductName);
                item.SubItems.Add(product.CategoryName);
                item.SubItems.Add(product.Quantity.ToString());
                item.SubItems.Add(product.Unit);
                item.SubItems.Add(product.SellingPrice.ToString("0.00"));

                string status = product.Quantity <= product.MinimumStock
                    ? "Low Stock"
                    : "In Stock";

                item.SubItems.Add(status);

                item.SubItems.Add(string.IsNullOrWhiteSpace(product.SupplierName)
                    ? "Not assigned"
                    : product.SupplierName);

                lvProducts.Items.Add(item);
            }
        }

        private void ClearProductForm()
        {
            txtProductCode.Clear();
            txtProductName.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;

            numPurchaseCost.Value = 0;
            numSellingPrice.Value = 0;
            numInitialQuantity.Value = 0;
            numMinimumStock.Value = 0;

            _productBeingEdited = null;
            btnAddProduct.Text = "Add Product";
            lvProducts.SelectedItems.Clear();
            ApplyRolePermissions();
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed)
            {
                return;
            }

            bool canEditPrices = _apiClient.IsAdmin || _productBeingEdited == null;

            btnAddProduct.Enabled = !busy;
            btnEditProduct.Enabled = !busy;
            btnDeleteProduct.Enabled = !busy && _apiClient.IsAdmin;
            btnClear.Enabled = !busy;
            btnBackToDashboard.Enabled = !busy;
            numPurchaseCost.Enabled = !busy && canEditPrices;
            numSellingPrice.Enabled = !busy && canEditPrices;

            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
