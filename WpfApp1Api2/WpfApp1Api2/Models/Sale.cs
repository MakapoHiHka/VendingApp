using System.Text.Json.Serialization;

namespace WpfApp1Api2.Models
{
    public class Sale
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("vendingMachineId")]
        public long VendingMachineId { get; set; }

        [JsonPropertyName("productId")]
        public long ProductId { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("totalAmount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("saleDateTime")]
        public DateTime SaleDateTime { get; set; }

        [JsonPropertyName("paymentMethod")]
        public string PaymentMethod { get; set; } = string.Empty; // CASH, CARD, QR

        // 👇 Запрос на создание продажи
        public class SaleRequest
        {
            [JsonPropertyName("vendingMachineId")]
            public long VendingMachineId { get; set; }

            [JsonPropertyName("productId")]
            public long ProductId { get; set; }

            [JsonPropertyName("quantity")]
            public int Quantity { get; set; }

            [JsonPropertyName("totalAmount")]
            public decimal TotalAmount { get; set; }

            [JsonPropertyName("saleDateTime")]
            public DateTime SaleDateTime { get; set; }

            [JsonPropertyName("paymentMethod")]
            public string PaymentMethod { get; set; } = string.Empty;
        }

        // 👇 Ответ от сервера
        public class SaleResponse
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("vendingMachineId")]
            public long VendingMachineId { get; set; }

            [JsonPropertyName("productId")]
            public long ProductId { get; set; }

            [JsonPropertyName("quantity")]
            public int Quantity { get; set; }

            [JsonPropertyName("totalAmount")]
            public decimal TotalAmount { get; set; }

            [JsonPropertyName("saleDateTime")]
            public DateTime SaleDateTime { get; set; }

            [JsonPropertyName("paymentMethod")]
            public string PaymentMethod { get; set; } = string.Empty;
        }
    }
}