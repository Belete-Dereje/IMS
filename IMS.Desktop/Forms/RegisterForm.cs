using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class RegisterForm : Form
    {
        private readonly ApiClient _apiClient;

        public RegisterForm() : this(new ApiClient())
        {
        }

        public RegisterForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
        }

        private async void btnCreateAccount_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in Full Name, Username, and Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCreateAccount.Enabled = false;
            try
            {
                var request = new RegisterRequestDto
                {
                    FullName = fullName,
                    Username = username,
                    Password = password
                };

                await _apiClient.RegisterAsync(request);

                MessageBox.Show(
                    "Account created successfully! You can now log in.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "Cannot connect to the API. Make sure IMS.API is running.\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    "The request timed out. Please check that IMS.API is running and try again.",
                    "Timeout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnCreateAccount.Enabled = true;
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
