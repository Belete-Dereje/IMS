using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class CatagoriesForm : Form
    {
        private readonly ApiClient _apiClient;
        private readonly List<CategoryDto> _categories = new();
        private CategoryDto? _categoryBeingEdited;

        public CatagoriesForm() : this(new ApiClient())
        {
        }

        public CatagoriesForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private async void CatagoriesForm_Load(object? sender, EventArgs e)
        {
            ApplyRolePermissions();
            await LoadCategoriesAsync();
        }

        private void ApplyRolePermissions()
        {
            btnDeleteCategory.Enabled = _apiClient.IsAdmin;
        }

        private async Task LoadCategoriesAsync()
        {
            SetBusy(true);

            try
            {
                List<CategoryDto> categories = await _apiClient.GetCategoriesAsync();

                _categories.Clear();
                _categories.AddRange(categories);

                RefreshCategoryList();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("load categories", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void RefreshCategoryList()
        {
            string searchText = txtSearchCategories.Text.Trim();

            lvCategories.Items.Clear();

            foreach (CategoryDto category in _categories)
            {
                if (!string.IsNullOrWhiteSpace(searchText) &&
                    category.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(category.Name)
                {
                    Tag = category
                };

                lvCategories.Items.Add(item);
            }
        }

        private async void btnAddCategory_Click(object? sender, EventArgs e)
        {
            string newCategory = txtCategoryName.Text.Trim();

            if (newCategory == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            bool categoryExists = _categories.Any(category =>
                category.Id != _categoryBeingEdited?.Id &&
                category.Name.Equals(newCategory, StringComparison.OrdinalIgnoreCase));

            if (categoryExists)
            {
                MessageBox.Show("This category already exists.");
                return;
            }

            SetBusy(true);

            try
            {
                var request = new SaveCategoryDto
                {
                    Name = newCategory
                };

                bool isUpdating = _categoryBeingEdited != null;

                if (_categoryBeingEdited == null)
                {
                    CategoryDto created = await _apiClient.CreateCategoryAsync(request);
                    _categories.Add(created);
                    MessageBox.Show("Category added successfully.");
                }
                else
                {
                    CategoryDto updated = await _apiClient.UpdateCategoryAsync(
                        _categoryBeingEdited.Id,
                        request);

                    int index = _categories.FindIndex(
                        category => category.Id == updated.Id);

                    if (index >= 0)
                    {
                        _categories[index] = updated;
                    }

                    MessageBox.Show("Category updated successfully.");
                }

                RefreshCategoryList();
                ClearCategoryForm();
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("save the category", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (lvCategories.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a category first.");
                return;
            }

            if (lvCategories.SelectedItems[0].Tag is not CategoryDto selectedCategory)
            {
                MessageBox.Show("Category not found.");
                return;
            }

            txtCategoryName.Text = selectedCategory.Name;
            _categoryBeingEdited = selectedCategory;
            btnAddCategory.Text = "Update Category";

            MessageBox.Show("Category loaded into the form.");
        }

        private async void btnDeleteCategory_Click(object? sender, EventArgs e)
        {
            if (!_apiClient.IsAdmin)
            {
                MessageBox.Show("Only admin can delete categories.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lvCategories.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            if (lvCategories.SelectedItems[0].Tag is not CategoryDto selectedCategory)
            {
                MessageBox.Show("Category not found.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this category?",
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
                await _apiClient.DeleteCategoryAsync(selectedCategory.Id);

                _categories.RemoveAll(category => category.Id == selectedCategory.Id);

                if (_categoryBeingEdited?.Id == selectedCategory.Id)
                {
                    ClearCategoryForm();
                }

                RefreshCategoryList();

                MessageBox.Show("Category deleted successfully.");
            }
            catch (Exception ex)
            {
                ApiErrorDialog.Show("delete the category", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnClearCategory_Click(object sender, EventArgs e)
        {
            ClearCategoryForm();
        }

        private void ClearCategoryForm()
        {
            txtCategoryName.Clear();
            _categoryBeingEdited = null;
            btnAddCategory.Text = "Add Category";
            lvCategories.SelectedItems.Clear();
            ApplyRolePermissions();
        }

        private void txtSearchCategories_TextChanged(object sender, EventArgs e)
        {
            RefreshCategoryList();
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

            btnAddCategory.Enabled = !busy;
            btnEditCategory.Enabled = !busy;
            btnDeleteCategory.Enabled = !busy && _apiClient.IsAdmin;
            btnClearCategory.Enabled = !busy;
            btnBackToDashboard.Enabled = !busy;

            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
