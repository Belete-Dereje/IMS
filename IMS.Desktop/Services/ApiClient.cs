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

        // GET: api/categories
        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/categories");
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>()
                ?? new List<CategoryDto>();
        }

        // POST: api/categories
        public async Task<CategoryDto> CreateCategoryAsync(SaveCategoryDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/categories", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<CategoryDto>(response);
        }

        // PUT: api/categories/{id}
        public async Task<CategoryDto> UpdateCategoryAsync(int id, SaveCategoryDto request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<CategoryDto>(response);
        }

        // DELETE: api/categories/{id}
        public async Task DeleteCategoryAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/categories/{id}");
            await EnsureSuccessWithMessageAsync(response);
        }

        // GET: api/suppliers
        public async Task<List<SupplierDto>> GetSuppliersAsync()
        {
            var response = await _httpClient.GetAsync("api/suppliers");
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<SupplierDto>>()
                ?? new List<SupplierDto>();
        }

        // POST: api/suppliers
        public async Task<SupplierDto> CreateSupplierAsync(SaveSupplierDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/suppliers", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<SupplierDto>(response);
        }

        // PUT: api/suppliers/{id}
        public async Task<SupplierDto> UpdateSupplierAsync(int id, SaveSupplierDto request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/suppliers/{id}", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<SupplierDto>(response);
        }

        // DELETE: api/suppliers/{id}
        public async Task DeleteSupplierAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/suppliers/{id}");
            await EnsureSuccessWithMessageAsync(response);
        }

        // GET: api/products
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            var response = await _httpClient.GetAsync("api/products");
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<ProductDto>>()
                ?? new List<ProductDto>();
        }

        // POST: api/products
        public async Task<ProductDto> CreateProductAsync(SaveProductDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/products", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<ProductDto>(response);
        }

        // PUT: api/products/{id}
        public async Task<ProductDto> UpdateProductAsync(int id, SaveProductDto request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", request);
            await EnsureSuccessWithMessageAsync(response);

            return await ReadRequiredAsync<ProductDto>(response);
        }

        // DELETE: api/products/{id}
        public async Task DeleteProductAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/products/{id}");
            await EnsureSuccessWithMessageAsync(response);
        }

        // POST: api/transactions/stock-in
        public async Task<StockTransactionDto> StockInAsync(StockInRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/transactions/stock-in", request);
            await EnsureSuccessWithMessageAsync(response);
            return await ReadRequiredAsync<StockTransactionDto>(response);
        }

        // POST: api/transactions/stock-out
        public async Task<StockTransactionDto> StockOutAsync(StockOutRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/transactions/stock-out", request);
            await EnsureSuccessWithMessageAsync(response);
            return await ReadRequiredAsync<StockTransactionDto>(response);
        }


        // GET: api/transactions
        public async Task<List<StockTransactionDto>> GetTransactionsAsync(
            int? productId = null,
            string? type = null,
            DateTime? from = null,
            DateTime? to = null)
        {
            var query = new List<string>();

            if (productId.HasValue)
            {
                query.Add($"productId={productId.Value}");
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                query.Add($"type={Uri.EscapeDataString(type)}");
            }

            if (from.HasValue)
            {
                query.Add($"from={Uri.EscapeDataString(from.Value.ToString("o"))}");
            }

            if (to.HasValue)
            {
                query.Add($"to={Uri.EscapeDataString(to.Value.ToString("o"))}");
            }

            string url = "api/transactions";
            if (query.Count > 0)
            {
                url += "?" + string.Join("&", query);
            }

            var response = await _httpClient.GetAsync(url);
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<StockTransactionDto>>()
                ?? new List<StockTransactionDto>();
        }

        // GET: api/Reports/dashboard
        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var response = await _httpClient.GetAsync("api/Reports/dashboard");
            await EnsureSuccessWithMessageAsync(response);
            return await ReadRequiredAsync<DashboardSummaryDto>(response);
        }

        // GET: api/Reports/low-stock
        public async Task<List<LowStockItemDto>> GetLowStockItemsAsync()
        {
            var response = await _httpClient.GetAsync("api/Reports/low-stock");
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<LowStockItemDto>>()
                ?? new List<LowStockItemDto>();
        }

        // GET: api/Reports/valuation
        public async Task<List<ValuationItemDto>> GetValuationAsync()
        {
            var response = await _httpClient.GetAsync("api/Reports/valuation");
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<ValuationItemDto>>()
                ?? new List<ValuationItemDto>();
        }

        // GET: api/Reports/transactions
        public async Task<List<StockTransactionDto>> GetTransactionsReportAsync(
            DateTime? from = null,
            DateTime? to = null)
        {
            var query = new List<string>();

            if (from.HasValue)
            {
                query.Add($"from={Uri.EscapeDataString(from.Value.ToString("o"))}");
            }

            if (to.HasValue)
            {
                query.Add($"to={Uri.EscapeDataString(to.Value.ToString("o"))}");
            }

            string url = "api/Reports/transactions";

            if (query.Count > 0)
            {
                url += "?" + string.Join("&", query);
            }

            var response = await _httpClient.GetAsync(url);
            await EnsureSuccessWithMessageAsync(response);

            return await response.Content.ReadFromJsonAsync<List<StockTransactionDto>>()
                ?? new List<StockTransactionDto>();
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

        private static async Task<T> ReadRequiredAsync<T>(HttpResponseMessage response)
        {
            var result = await response.Content.ReadFromJsonAsync<T>();

            if (result == null)
            {
                throw new Exception("The API returned an empty response.");
            }

            return result;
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
