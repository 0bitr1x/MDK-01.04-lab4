using MDK_01._04_lab4.Models;
using MDK_01._04_lab4.Services;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace MDK_01._04_lab4.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IApiService _apiService;
        private string _serverUrl = "http://localhost:5000";
        private string _statusMessage = "Готов к работе";
        private bool _isConnected;
        private bool _isLoggedIn;
        private Medicine? _selectedMedicine;
        
        
        private string _login = string.Empty;
        private string _password = string.Empty;
        
       
        private int _medicineCode;
        private string _medicineName = string.Empty;
        private DateTime _manufactureDate = DateTime.Now;
        private DateTime _expirationDate = DateTime.Now.AddYears(2);
        private int _packageCount;
        private int _pharmacyNumber;
        private decimal _cost;

        public MainViewModel(IApiService apiService)
        {
            _apiService = apiService;
            Medicines = new ObservableCollection<Medicine>();
            
            LoginCommand = new RelayCommand(_ => Login(), _ => false); 
            LogoutCommand = new RelayCommand(_ => Logout(), _ => IsLoggedIn);
            RefreshCommand = new RelayCommand(_ => _ = LoadMedicinesAsync(), _ => IsLoggedIn);
            AddCommand = new RelayCommand(_ => AddMedicine(), _ => IsLoggedIn && !string.IsNullOrWhiteSpace(MedicineName));
            UpdateCommand = new RelayCommand(_ => UpdateMedicine(), _ => IsLoggedIn && SelectedMedicine != null && !string.IsNullOrWhiteSpace(MedicineName));
            DeleteCommand = new RelayCommand(_ => DeleteMedicine(), _ => IsLoggedIn && SelectedMedicine != null);
        }

        public ObservableCollection<Medicine> Medicines { get; }

        public string ServerUrl
        {
            get => _serverUrl;
            set => SetProperty(ref _serverUrl, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsConnected
        {
            get => _isConnected;
            set => SetProperty(ref _isConnected, value);
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set => SetProperty(ref _isLoggedIn, value);
        }

        public string UserLogin
        {
            get => _login;
            set
            {
                if (SetProperty(ref _login, value))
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

        public Medicine? SelectedMedicine
        {
            get => _selectedMedicine;
            set
            {
                if (SetProperty(ref _selectedMedicine, value))
                {
                    if (value != null)
                    {
                        MedicineCode = value.MedicineCode;
                        MedicineName = value.MedicineName;
                        ManufactureDate = value.ManufactureDate;
                        ExpirationDate = value.ExpirationDate;
                        PackageCount = value.PackageCount;
                        PharmacyNumber = value.PharmacyNumber;
                        Cost = value.Cost;
                    }
                    else
                    {
                        ClearForm();
                    }
                }
            }
        }

        public int MedicineCode
        {
            get => _medicineCode;
            set => SetProperty(ref _medicineCode, value);
        }

        public string MedicineName
        {
            get => _medicineName;
            set
            {
                if (SetProperty(ref _medicineName, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public DateTime ManufactureDate
        {
            get => _manufactureDate;
            set => SetProperty(ref _manufactureDate, value);
        }

        public DateTime ExpirationDate
        {
            get => _expirationDate;
            set => SetProperty(ref _expirationDate, value);
        }

        public int PackageCount
        {
            get => _packageCount;
            set => SetProperty(ref _packageCount, value);
        }

        public int PharmacyNumber
        {
            get => _pharmacyNumber;
            set => SetProperty(ref _pharmacyNumber, value);
        }

        public decimal Cost
        {
            get => _cost;
            set => SetProperty(ref _cost, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        private async void Login()
        {
            try
            {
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
                    IsLoggedIn = true;
                    IsConnected = true;
                    StatusMessage = $"Вход выполнен: {loginResponse.Username}";
                    _ = LoadMedicinesAsync();
                }
                else
                {
                    throw new Exception("Не удалось получить токен доступа");
                }
            }
            catch (Exception ex)
            {
                IsLoggedIn = false;
                IsConnected = false;
                StatusMessage = $"Ошибка входа: {ex.Message}";
                MessageBox.Show($"Не удалось войти в систему:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Logout()
        {
            IsLoggedIn = false;
            IsConnected = false;
            _apiService.Token = null;
            StatusMessage = "Выход выполнен";
            Medicines.Clear();
            ClearForm();
            SelectedMedicine = null;
            Password = string.Empty;
        }

        public async Task LoadMedicinesAsync()
        {
            if (!IsLoggedIn) return;

            try
            {
                StatusMessage = "Загрузка данных...";
                var data = await _apiService.GetAsync("/api/medicines");
                
                var medicines = JsonSerializer.Deserialize<List<Medicine>>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Medicines.Clear();
                if (medicines != null)
                {
                    foreach (var medicine in medicines)
                    {
                        Medicines.Add(medicine);
                    }
                }

                StatusMessage = $"Загружено записей: {Medicines.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
                var errorMessage = ex.Message.Contains("401") 
                    ? "Токен истек или недействителен. Войдите заново."
                    : $"Не удалось загрузить данные:\n{ex.Message}";
                MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                
                if (ex.Message.Contains("401"))
                {
                    Logout();
                }
            }
        }

        private async void LoadMedicines()
        {
            await LoadMedicinesAsync();
        }

        private async void AddMedicine()
        {
            if (!IsLoggedIn || string.IsNullOrWhiteSpace(MedicineName)) return;

            try
            {
                StatusMessage = "Добавление записи...";
                var newMedicine = new Medicine
                {
                    MedicineCode = MedicineCode,
                    MedicineName = MedicineName,
                    ManufactureDate = ManufactureDate,
                    ExpirationDate = ExpirationDate,
                    PackageCount = PackageCount,
                    PharmacyNumber = PharmacyNumber,
                    Cost = Cost
                };

                var json = JsonSerializer.Serialize(newMedicine, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                var response = await _apiService.PostAsync("/api/medicines", json);
                
                var createdMedicine = JsonSerializer.Deserialize<Medicine>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (createdMedicine != null)
                {
                    Medicines.Add(createdMedicine);
                    ClearForm();
                    StatusMessage = "Запись добавлена";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка добавления: {ex.Message}";
                MessageBox.Show($"Не удалось добавить запись:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UpdateMedicine()
        {
            if (!IsLoggedIn || SelectedMedicine == null || string.IsNullOrWhiteSpace(MedicineName)) return;

            try
            {
                StatusMessage = "Обновление записи...";
                var updatedMedicine = new Medicine
                {
                    Id = SelectedMedicine.Id,
                    MedicineCode = MedicineCode,
                    MedicineName = MedicineName,
                    ManufactureDate = ManufactureDate,
                    ExpirationDate = ExpirationDate,
                    PackageCount = PackageCount,
                    PharmacyNumber = PharmacyNumber,
                    Cost = Cost
                };

                var json = JsonSerializer.Serialize(updatedMedicine, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                var response = await _apiService.PutAsync("/api/medicines", json);
                
                var result = JsonSerializer.Deserialize<Medicine>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result != null)
                {
                    var index = Medicines.IndexOf(SelectedMedicine);
                    if (index >= 0)
                    {
                        Medicines[index] = result;
                        SelectedMedicine = result;
                    }
                    StatusMessage = "Запись обновлена";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка обновления: {ex.Message}";
                MessageBox.Show($"Не удалось обновить запись:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteMedicine()
        {
            if (!IsLoggedIn || SelectedMedicine == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить лекарство '{SelectedMedicine.MedicineName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                StatusMessage = "Удаление записи...";
                var success = await _apiService.DeleteAsync($"/api/medicines/{SelectedMedicine.Id}");
                
                if (success)
                {
                    Medicines.Remove(SelectedMedicine);
                    ClearForm();
                    StatusMessage = "Запись удалена";
                }
                else
                {
                    StatusMessage = "Ошибка удаления";
                    MessageBox.Show("Не удалось удалить запись", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка удаления: {ex.Message}";
                MessageBox.Show($"Не удалось удалить запись:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            MedicineCode = 0;
            MedicineName = string.Empty;
            ManufactureDate = DateTime.Now;
            ExpirationDate = DateTime.Now.AddYears(2);
            PackageCount = 0;
            PharmacyNumber = 0;
            Cost = 0;
        }
    }
}
