using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class SuppliersForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<SupplierDto> _suppliers = new();
        private SupplierDto? _supplierBeingEdited;

        public SuppliersForm() : this(new ApiClient())
        {
        }

        public SuppliersForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private async void SuppliersForm_Load(object? sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private async Task LoadSuppliersAsync()
        {
            SetBusy(true);

            try
            {
                List<SupplierDto> suppliers = await _apiClient.GetSuppliersAsync();

                _suppliers.Clear();
                _suppliers.AddRange(suppliers);

                RefreshSupplierList();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load suppliers", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void RefreshSupplierList()
        {
            string searchText = txtSearchSuppliers.Text.Trim();

            lvSuppliers.Items.Clear();

            foreach (SupplierDto supplier in _suppliers)
            {
                if (supplier.SupplierCode.IndexOf(
                        searchText, StringComparison.OrdinalIgnoreCase) < 0 &&
                    supplier.SupplierName.IndexOf(
                        searchText, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(supplier.SupplierCode)
                {
                    Tag = supplier
                };

                item.SubItems.Add(supplier.SupplierName);
                item.SubItems.Add(supplier.Phone);
                item.SubItems.Add(supplier.Email);
                item.SubItems.Add(supplier.Address);

                lvSuppliers.Items.Add(item);
            }
        }

        private async void btnAddSupplier_Click(object? sender, EventArgs e)
        {
            string code = txtSupplierCode.Text.Trim();
            string name = txtSupplierName.Text.Trim();

            if (code == "" || name == "")
            {
                MessageBox.Show("Please enter the Supplier Code and Supplier Name.");
                return;
            }

            bool codeExists = _suppliers.Any(supplier =>
                supplier.Id != _supplierBeingEdited?.Id &&
                supplier.SupplierCode.Equals(
                    code, StringComparison.OrdinalIgnoreCase));

            if (codeExists)
            {
                MessageBox.Show("This supplier code already exists.");
                return;
            }

            SetBusy(true);

            try
            {
                var request = new SaveSupplierDto
                {
                    SupplierCode = code,
                    SupplierName = name,
                    Phone = txtSupplierPhone.Text.Trim(),
                    Email = txtSupplierEmail.Text.Trim(),
                    Address = txtSupplierAddress.Text.Trim()
                };

                if (_supplierBeingEdited == null)
                {
                    SupplierDto created = await _apiClient.CreateSupplierAsync(request);
                    _suppliers.Add(created);

                    MessageBox.Show("Supplier added successfully!");
                }
                else
                {
                    SupplierDto updated = await _apiClient.UpdateSupplierAsync(
                        _supplierBeingEdited.Id,
                        request);

                    int index = _suppliers.FindIndex(
                        supplier => supplier.Id == updated.Id);

                    if (index >= 0)
                    {
                        _suppliers[index] = updated;
                    }

                    MessageBox.Show("Supplier updated successfully!");
                }

                ClearSupplierForm();
                RefreshSupplierList();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("save the supplier", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            if (lvSuppliers.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a supplier first.");
                return;
            }

            if (lvSuppliers.SelectedItems[0].Tag is not SupplierDto supplier)
            {
                MessageBox.Show("Supplier not found.");
                return;
            }

            txtSupplierCode.Text = supplier.SupplierCode;
            txtSupplierName.Text = supplier.SupplierName;
            txtSupplierPhone.Text = supplier.Phone;
            txtSupplierEmail.Text = supplier.Email;
            txtSupplierAddress.Text = supplier.Address;

            _supplierBeingEdited = supplier;
            btnAddSupplier.Text = "Update Supplier";
        }

        private async void btnDeleteSupplier_Click(object? sender, EventArgs e)
        {
            if (lvSuppliers.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a supplier to delete.");
                return;
            }

            if (lvSuppliers.SelectedItems[0].Tag is not SupplierDto supplier)
            {
                MessageBox.Show("Supplier not found.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this supplier?",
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
                await _apiClient.DeleteSupplierAsync(supplier.Id);

                _suppliers.RemoveAll(item => item.Id == supplier.Id);

                ClearSupplierForm();
                RefreshSupplierList();

                MessageBox.Show("Supplier deleted successfully.");
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("delete the supplier", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void txtSearchSuppliers_TextChanged(object sender, EventArgs e)
        {
            RefreshSupplierList();
        }

        private void btnClearSupplier_Click(object sender, EventArgs e)
        {
            ClearSupplierForm();
        }

        private void ClearSupplierForm()
        {
            txtSupplierCode.Clear();
            txtSupplierName.Clear();
            txtSupplierPhone.Clear();
            txtSupplierEmail.Clear();
            txtSupplierAddress.Clear();

            _supplierBeingEdited = null;
            btnAddSupplier.Text = "Add Supplier";
            lvSuppliers.SelectedItems.Clear();
        }

        private void SetBusy(bool busy)
        {
            if (IsDisposed)
            {
                return;
            }

            btnAddSupplier.Enabled = !busy;
            btnEditSupplier.Enabled = !busy;
            btnDeleteSupplier.Enabled = !busy;
            btnClearSupplier.Enabled = !busy;

            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
