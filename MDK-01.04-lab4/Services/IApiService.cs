namespace MDK_01._04_lab4.Services
{
    public interface IApiService
    {
        string BaseUrl { get; set; }
        string? Token { get; set; }
        Task<string> LoginAsync(string login, string password);
        Task<string> GetAsync(string endpoint);
        Task<string> PostAsync(string endpoint, string content);
        Task<string> PutAsync(string endpoint, string content);
        Task<bool> DeleteAsync(string endpoint);
    }
}

