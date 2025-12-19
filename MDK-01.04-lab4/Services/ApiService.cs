using System.Net.Http;
using System.Text;

namespace MDK_01._04_lab4.Services
{
    public class ApiService : IApiService
    {
        private HttpClient _httpClient;
        private string _baseUrl;
        private string? _token;

        public string BaseUrl
        {
            get => _baseUrl;
            set
            {
                _baseUrl = value;
                _httpClient?.Dispose();
                _httpClient = new HttpClient
                {
                    BaseAddress = new Uri(_baseUrl),
                    Timeout = TimeSpan.FromSeconds(30)
                };
                UpdateAuthHeader();
            }
        }

        public string? Token
        {
            get => _token;
            set
            {
                _token = value;
                UpdateAuthHeader();
            }
        }

        public ApiService(string baseUrl = "http://localhost:5000")
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        private void UpdateAuthHeader()
        {
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
            if (!string.IsNullOrEmpty(_token))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
            }
        }

        public async Task<string> LoginAsync(string login, string password)
        {
            try
            {
                var loginRequest = new { login, password };
                var json = System.Text.Json.JsonSerializer.Serialize(loginRequest);
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("/login", httpContent);
                response.EnsureSuccessStatusCode();
                
                var responseContent = await response.Content.ReadAsStringAsync();
                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении запроса логина: {ex.Message}", ex);
            }
        }

        public async Task<string> GetAsync(string endpoint)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении GET запроса: {ex.Message}", ex);
            }
        }

        public async Task<string> PostAsync(string endpoint, string content)
        {
            try
            {
                var httpContent = new StringContent(content, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, httpContent);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении POST запроса: {ex.Message}", ex);
            }
        }

        public async Task<string> PutAsync(string endpoint, string content)
        {
            try
            {
                var httpContent = new StringContent(content, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync(endpoint, httpContent);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении PUT запроса: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(endpoint);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении DELETE запроса: {ex.Message}", ex);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}

