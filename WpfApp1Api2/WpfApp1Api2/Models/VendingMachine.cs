using System.Text.Json.Serialization;  // ✅ Нужно для работы JsonPropertyName

namespace WpfApp1Api2.Models
{
    public class VendingMachine
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty; // CARD, CASH, BOTH

        [JsonPropertyName("totalIncome")]
        public decimal TotalIncome { get; set; }

        [JsonPropertyName("serialNumber")]
        public string SerialNumber { get; set; } = string.Empty;

        // 👇 Добавляем атрибуты для остальных полей (camelCase для JSON)
        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = string.Empty;

        [JsonPropertyName("manufacturer")]
        public string Manufacturer { get; set; } = string.Empty;

        [JsonPropertyName("manufactureDate")]
        public DateTime ManufactureDate { get; set; }

        [JsonPropertyName("commissioningDate")]
        public DateTime CommissioningDate { get; set; }

        [JsonPropertyName("lastVerificationDate")]
        public DateTime? LastVerificationDate { get; set; }

        [JsonPropertyName("verificationIntervalMonths")]
        public int VerificationIntervalMonths { get; set; }

        [JsonPropertyName("resourceHours")]
        public long ResourceHours { get; set; }

        [JsonPropertyName("nextMaintenanceDate")]
        public DateTime? NextMaintenanceDate { get; set; }

        [JsonPropertyName("maintenanceDurationHours")]
        public int MaintenanceDurationHours { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty; // WORKING, BROKEN, UNDER_MAINTENANCE

        [JsonPropertyName("countryOfOrigin")]
        public string CountryOfOrigin { get; set; } = string.Empty;

        [JsonPropertyName("inventoryDate")]
        public DateTime InventoryDate { get; set; }

        [JsonPropertyName("lastVerifiedByEmployee")]
        public string LastVerifiedByEmployee { get; set; } = string.Empty;

        [JsonPropertyName("modemId")]
        public int? ModemId { get; set; }

        // Вложенный класс для запроса (CREATE/UPDATE)
        public class VendingMachineRequest
        {
            [JsonPropertyName("location")]
            public string Location { get; set; } = string.Empty;

            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("type")]
            public string Type { get; set; } = string.Empty;

            [JsonPropertyName("totalIncome")]
            public decimal TotalIncome { get; set; }

            [JsonPropertyName("serialNumber")]
            public string SerialNumber { get; set; } = string.Empty;

            [JsonPropertyName("inventoryNumber")]
            public string InventoryNumber { get; set; } = string.Empty;

            [JsonPropertyName("manufacturer")]
            public string Manufacturer { get; set; } = string.Empty;

            [JsonPropertyName("manufactureDate")]
            public DateTime ManufactureDate { get; set; }

            [JsonPropertyName("commissioningDate")]
            public DateTime CommissioningDate { get; set; }

            [JsonPropertyName("lastVerificationDate")]
            public DateTime? LastVerificationDate { get; set; }

            [JsonPropertyName("verificationIntervalMonths")]
            public int VerificationIntervalMonths { get; set; }

            [JsonPropertyName("resourceHours")]
            public long ResourceHours { get; set; }

            [JsonPropertyName("nextMaintenanceDate")]
            public DateTime? NextMaintenanceDate { get; set; }

            [JsonPropertyName("maintenanceDurationHours")]
            public int MaintenanceDurationHours { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; } = string.Empty;

            [JsonPropertyName("countryOfOrigin")]
            public string CountryOfOrigin { get; set; } = string.Empty;

            [JsonPropertyName("inventoryDate")]
            public DateTime InventoryDate { get; set; }

            [JsonPropertyName("lastVerifiedByEmployee")]
            public string LastVerifiedByEmployee { get; set; } = string.Empty;
        }

        //Вложенный класс для ответа от сервера
        public class VendingMachineResponse
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("location")]
            public string Location { get; set; } = string.Empty;

            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("type")]
            public string Type { get; set; } = string.Empty;

            [JsonPropertyName("totalIncome")]
            public decimal TotalIncome { get; set; }

            [JsonPropertyName("serialNumber")]
            public string SerialNumber { get; set; } = string.Empty;

            [JsonPropertyName("inventoryNumber")]
            public string InventoryNumber { get; set; } = string.Empty;

            [JsonPropertyName("manufacturer")]
            public string Manufacturer { get; set; } = string.Empty;

            [JsonPropertyName("manufactureDate")]
            public DateTime ManufactureDate { get; set; }

            [JsonPropertyName("commissioningDate")]
            public DateTime CommissioningDate { get; set; }

            [JsonPropertyName("lastVerificationDate")]
            public DateTime? LastVerificationDate { get; set; }

            [JsonPropertyName("verificationIntervalMonths")]
            public int VerificationIntervalMonths { get; set; }

            [JsonPropertyName("resourceHours")]
            public long ResourceHours { get; set; }

            [JsonPropertyName("nextMaintenanceDate")]
            public DateTime? NextMaintenanceDate { get; set; }

            [JsonPropertyName("maintenanceDurationHours")]
            public int MaintenanceDurationHours { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; } = string.Empty;

            [JsonPropertyName("countryOfOrigin")]
            public string CountryOfOrigin { get; set; } = string.Empty;

            [JsonPropertyName("inventoryDate")]
            public DateTime InventoryDate { get; set; }

            [JsonPropertyName("lastVerifiedByEmployee")]
            public string LastVerifiedByEmployee { get; set; } = string.Empty;
        }
    }
}