using IMS.Desktop.Models;
using IMS.Desktop.Services;

namespace IMS
{
    public partial class LoginForm : Form
    {
        private readonly ApiClient _apiClient = new ApiClient();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(_apiClient);

            registerForm.FormClosed += (s, args) => this.Show();

            this.Hide();
            registerForm.Show();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var request = new LoginRequestDto
                {
                    Username = username,
                    Password = password
                };

                var auth = await _apiClient.LoginAsync(request);

                if (auth == null)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DashboardForm dashboard = new DashboardForm(_apiClient);
                dashboard.FormClosed += (s, args) =>
                {
                    if (dashboard.IsLogout)
                    {
                        txtPassword.Clear();
                        Show();
                    }
                    else
                    {
                        Close();
                    }
                };

                this.Hide();
                dashboard.Show();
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
                MessageBox.Show(ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
