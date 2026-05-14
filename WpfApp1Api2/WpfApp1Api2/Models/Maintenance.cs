using System.Text.Json.Serialization;

namespace WpfApp1Api2.Models
{
    public class Maintenance
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("vendingMachineId")]
        public long VendingMachineId { get; set; }

        [JsonPropertyName("maintenanceDate")]
        public DateTime MaintenanceDate { get; set; }

        [JsonPropertyName("workDescription")]
        public string WorkDescription { get; set; } = string.Empty;

        [JsonPropertyName("issues")]
        public string? Issues { get; set; }

        [JsonPropertyName("executor")]
        public string Executor { get; set; } = string.Empty;

        // 👇 Запрос на создание записи о обслуживании
        public class MaintenanceRequest
        {
            [JsonPropertyName("vendingMachineId")]
            public long VendingMachineId { get; set; }

            [JsonPropertyName("maintenanceDate")]
            public DateTime MaintenanceDate { get; set; }

            [JsonPropertyName("workDescription")]
            public string WorkDescription { get; set; } = string.Empty;

            [JsonPropertyName("issues")]
            public string? Issues { get; set; }

            [JsonPropertyName("executor")]
            public string Executor { get; set; } = string.Empty;
        }

        // 👇 Ответ от сервера
        public class MaintenanceResponse
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("vendingMachineId")]
            public long VendingMachineId { get; set; }

            [JsonPropertyName("maintenanceDate")]
            public DateTime MaintenanceDate { get; set; }

            [JsonPropertyName("workDescription")]
            public string WorkDescription { get; set; } = string.Empty;

            [JsonPropertyName("issues")]
            public string? Issues { get; set; }

            [JsonPropertyName("executor")]
            public string Executor { get; set; } = string.Empty;
        }
    }
}