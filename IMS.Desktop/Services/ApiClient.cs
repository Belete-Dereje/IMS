using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using IMS.Desktop.Models;

namespace IMS.Desktop.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public AuthResponseDto? CurrentUser { get; private set; }
        public bool IsAdmin => string.Equals(CurrentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public ApiClient() : this(LoadBaseUrl())
        {
        }

        public ApiClient(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        // POST: api/auth/login
        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            await EnsureSuccessWithMessageAsync(response);

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            SetSession(auth);
            return auth;
        }

        // POST: api/auth/register
        public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        }

        public void Logout()
        {
            CurrentUser = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        private void SetSession(AuthResponseDto? auth)
        {
            CurrentUser = auth;

            if (auth != null && !string.IsNullOrWhiteSpace(auth.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", auth.Token);
            }
        }

        private static async Task EnsureSuccessWithMessageAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string? errorMessage = null;
            try
            {
                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (doc.RootElement.TryGetProperty("message", out var msg))
                {
                    errorMessage = msg.GetString();
                }
            }
            catch
            {
                // Ignore JSON parse errors and fall back to status reason
            }

            throw new Exception(errorMessage ?? $"API request failed ({(int)response.StatusCode} {response.ReasonPhrase}).");
        }

        private static string LoadBaseUrl()
        {
            string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(configPath))
            {
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
                    if (doc.RootElement.TryGetProperty("ApiSettings", out var apiSettings) &&
                        apiSettings.TryGetProperty("BaseUrl", out var baseUrl) &&
                        !string.IsNullOrWhiteSpace(baseUrl.GetString()))
                    {
                        return baseUrl.GetString()!;
                    }
                }
                catch
                {
                    // Fall back to default URL
                }
            }

            return "https://localhost:7072/";
        }
    }
}
