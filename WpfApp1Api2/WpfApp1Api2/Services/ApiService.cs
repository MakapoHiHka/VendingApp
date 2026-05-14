using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WpfApp1Api2.Models;
using static WpfApp1Api2.Models.VendingMachine;

namespace WpfApp1Api2.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:8080";

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
        }

        // Установка токена авторизации
        public void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // Универсальный метод GET
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<T>(json);
                }
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GET error: {ex.Message}");
                return default;
            }
        }

        // Универсальный метод POST
        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TResponse>(responseJson);
                }
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"POST error: {ex.Message}");
                return default;
            }
        }

        // Универсальный метод PUT
        public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, long id, TRequest data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{endpoint}/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TResponse>(responseJson);
                }
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PUT error: {ex.Message}");
                return default;
            }
        }

        // Универсальный метод DELETE
        public async Task<bool> DeleteAsync(string endpoint, long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{endpoint}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DELETE error: {ex.Message}");
                return false;
            }
        }

        // Получить все торговые автоматы
        public async Task<List<VendingMachine.VendingMachineResponse>?> GetAllVendingMachines()
        {
            return await GetAsync<List<VendingMachine.VendingMachineResponse>>("/api/vending-machines");
        }

        // Получить все продажи
        public async Task<List<Sale.SaleResponse>?> GetAllSales()
        {
            return await GetAsync<List<Sale.SaleResponse>>("/api/sales");
        }

        // Получить все продукты
        public async Task<List<Product.ProductResponse>?> GetAllProducts()
        {
            return await GetAsync<List<Product.ProductResponse>>("/api/products");
        }

        // Получить все обслуживания
        public async Task<List<Maintenance.MaintenanceResponse>?> GetAllMaintenance()
        {
            return await GetAsync<List<Maintenance.MaintenanceResponse>>("/api/maintenance");
        }

        /// <summary>
        /// Создание нового торгового автомата (POST /api/vending-machines)
        /// </summary>
        public async Task<VendingMachineResponse?> CreateVendingMachineAsync(VendingMachineRequest request)
        {
            return await PostAsync<VendingMachineRequest, VendingMachineResponse>("/api/vending-machines", request);
        }
    }
}