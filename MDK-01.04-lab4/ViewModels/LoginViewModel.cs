using MDK_01._04_lab4.Models;
using MDK_01._04_lab4.Services;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace MDK_01._04_lab4.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IApiService _apiService;
        private string _serverUrl = "http://localhost:5000";
        private string _userLogin = string.Empty;
        private string _password = string.Empty;
        private string _statusMessage = "Введите данные для входа";
        private bool _isLoading;

        public LoginViewModel(IApiService apiService)
        {
            _apiService = apiService;
            LoginCommand = new RelayCommand(_ => Login(), _ => !IsLoading && !string.IsNullOrWhiteSpace(UserLogin) && !string.IsNullOrWhiteSpace(Password));
        }

        public string ServerUrl
        {
            get => _serverUrl;
            set => SetProperty(ref _serverUrl, value);
        }

        public string UserLogin
        {
            get => _userLogin;
            set
            {
                if (SetProperty(ref _userLogin, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (SetProperty(ref _password, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public ICommand LoginCommand { get; }

        public event EventHandler<LoginSuccessEventArgs>? LoginSuccess;

        private async void Login()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Вход в систему...";
                
                // Обновляем базовый URL сервиса
                if (_apiService is ApiService apiService)
                {
                    apiService.BaseUrl = ServerUrl;
                }
                
                var response = await _apiService.LoginAsync(UserLogin, Password);
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.AccessToken))
                {
                    _apiService.Token = loginResponse.AccessToken;
                    StatusMessage = $"Вход выполнен: {loginResponse.Username}";
                    
                  
                    LoginSuccess?.Invoke(this, new LoginSuccessEventArgs
                    {
                        Token = loginResponse.AccessToken,
                        Username = loginResponse.Username,
                        ServerUrl = ServerUrl
                    });
                }
                else
                {
                    throw new Exception("Не удалось получить токен доступа");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка входа: {ex.Message}";
                MessageBox.Show($"Не удалось войти в систему:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    public class LoginSuccessEventArgs : EventArgs
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string ServerUrl { get; set; } = string.Empty;
    }
}

