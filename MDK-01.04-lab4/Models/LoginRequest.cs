using System.Text.Json.Serialization;

namespace MDK_01._04_lab4.Models
{
    public class LoginRequest
    {
        [JsonPropertyName("login")]
        public string Login { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;
    }
}

