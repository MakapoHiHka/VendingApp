using System.Text.Json.Serialization;

namespace WpfApp1Api2.Models
{
    public class Product
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("quantityInStock")]
        public int QuantityInStock { get; set; }

        [JsonPropertyName("minStockThreshold")]
        public int MinStockThreshold { get; set; }

        [JsonPropertyName("salesTendency")]
        public double SalesTendency { get; set; }

        // 👇 Запрос на создание/обновление товара
        public class ProductRequest
        {
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("description")]
            public string? Description { get; set; }

            [JsonPropertyName("price")]
            public decimal Price { get; set; }

            [JsonPropertyName("quantityInStock")]
            public int QuantityInStock { get; set; }

            [JsonPropertyName("minStockThreshold")]
            public int MinStockThreshold { get; set; }

            [JsonPropertyName("salesTendency")]
            public double SalesTendency { get; set; }
        }

        // 👇 Ответ от сервера
        public class ProductResponse
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("description")]
            public string? Description { get; set; }

            [JsonPropertyName("price")]
            public decimal Price { get; set; }

            [JsonPropertyName("quantityInStock")]
            public int QuantityInStock { get; set; }

            [JsonPropertyName("minStockThreshold")]
            public int MinStockThreshold { get; set; }

            [JsonPropertyName("salesTendency")]
            public double SalesTendency { get; set; }
        }
    }
}