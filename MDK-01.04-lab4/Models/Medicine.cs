using System.Text.Json.Serialization;

namespace MDK_01._04_lab4.Models
{
    public class Medicine : BaseModel
    {
        [JsonPropertyName("medicineId")]
        public override long Id { get; set; }

        [JsonPropertyName("medicineCode")]
        public int MedicineCode { get; set; }

        [JsonPropertyName("medicineName")]
        public string MedicineName { get; set; } = string.Empty;

        [JsonPropertyName("manufactureDate")]
        public DateTime ManufactureDate { get; set; }

        [JsonPropertyName("expirationDate")]
        public DateTime ExpirationDate { get; set; }

        [JsonPropertyName("packageCount")]
        public int PackageCount { get; set; }

        [JsonPropertyName("pharmacyNumber")]
        public int PharmacyNumber { get; set; }

        [JsonPropertyName("cost")]
        public decimal Cost { get; set; }
    }
}

