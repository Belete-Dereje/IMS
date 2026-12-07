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
            await LoadCategoriesAsync();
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
                if (category.Name.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) < 0)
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

        private void txtSearchCategories_TextChanged(object sender, EventArgs e)
        {
            RefreshCategoryList();
        }

        private async void btnAddCategory_Click(object? sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();

            if (categoryName == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            bool alreadyExists = _categories.Any(category =>
                category.Id != _categoryBeingEdited?.Id &&
                category.Name.Equals(
                    categoryName,
                    StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                MessageBox.Show("This category already exists.");
                return;
            }

            SetBusy(true);

            try
            {
                var request = new SaveCategoryDto { Name = categoryName };

                if (_categoryBeingEdited == null)
                {
                    CategoryDto created = await _apiClient.CreateCategoryAsync(request);
                    _categories.Add(created);

                    MessageBox.Show(
                        "Category added successfully!",
                        "Inventory Management System");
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

                    MessageBox.Show(
                        "Category updated successfully!",
                        "Inventory Management System");
                }

                ClearCategoryForm();
                RefreshCategoryList();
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
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (lvCategories.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a category first.");
                return;
            }

            if (lvCategories.SelectedItems[0].Tag is not CategoryDto category)
            {
                MessageBox.Show("Category not found.");
                return;
            }

            txtCategoryName.Text = category.Name;
            _categoryBeingEdited = category;
            btnAddCategory.Text = "Update Category";
        }

        private async void btnDeleteCategory_Click(object? sender, EventArgs e)
        {
            if (lvCategories.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a category first.");
                return;
            }

            if (lvCategories.SelectedItems[0].Tag is not CategoryDto category)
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
                await _apiClient.DeleteCategoryAsync(category.Id);

                _categories.RemoveAll(item => item.Id == category.Id);

                ClearCategoryForm();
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
            btnDeleteCategory.Enabled = !busy;
            btnClearCategory.Enabled = !busy;
            btnBackToDashboard.Enabled = !busy;

            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
