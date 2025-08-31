using Microsoft.AspNetCore.Mvc;
using GadgetHub.Client.Web.Models;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;
using System.Text.Json;
using System.Text;
using System.Diagnostics;

namespace GadgetHub.Client.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<HomeController> _logger;
        private readonly string _apiGatewayUrl;

        public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _apiGatewayUrl = configuration["ApiGatewayUrl"] ?? "https://localhost:7100";
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync($"{_apiGatewayUrl}/api/products");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var products = JsonSerializer.Deserialize<List<Product>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    return View(products ?? new List<Product>());
                }
                
                return View(new List<Product>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products");
                return View(new List<Product>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> RequestQuotation([FromBody] QuotationRequestDto request)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync($"{_apiGatewayUrl}/api/quotations/request", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var quotationResponse = JsonSerializer.Deserialize<QuotationResponseDto>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    return Json(new { success = true, data = quotationResponse });
                }
                
                return Json(new { success = false, message = "Failed to request quotation" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotation");
                return Json(new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto orderRequest)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var json = JsonSerializer.Serialize(orderRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync($"{_apiGatewayUrl}/api/orders", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var orderResponse = JsonSerializer.Deserialize<OrderDto>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    return Json(new { success = true, data = orderResponse });
                }
                
                return Json(new { success = false, message = "Failed to place order" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order");
                return Json(new { success = false, message = "Internal server error" });
            }
        }

        public async Task<IActionResult> Orders(int customerId = 1)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync($"{_apiGatewayUrl}/api/orders/customer/{customerId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var orders = JsonSerializer.Deserialize<List<OrderDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    return View(orders ?? new List<OrderDto>());
                }
                
                return View(new List<OrderDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders");
                return View(new List<OrderDto>());
            }
        }

        public async Task<IActionResult> OrderTracking(int orderId)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync($"{_apiGatewayUrl}/api/orders/{orderId}/tracking");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var tracking = JsonSerializer.Deserialize<object>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    ViewBag.TrackingData = content;
                    return View();
                }
                
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order tracking");
                return StatusCode(500);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
