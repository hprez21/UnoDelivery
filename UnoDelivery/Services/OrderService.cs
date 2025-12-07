using System.Net.Http.Json;
using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Implementation of order service using HttpClient
/// </summary>
public class OrderService : IOrderService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthStateService _authStateService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(HttpClient httpClient, IAuthStateService authStateService, ILogger<OrderService> logger)
    {
        _httpClient = httpClient;
        _authStateService = authStateService;
        _logger = logger;
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(CancellationToken ct = default)
    {
        if (!_authStateService.IsAuthenticated)
        {
            _logger.LogWarning("Attempted to get orders without authentication");
            return new List<OrderDto>();
        }

        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<OrderDto>>($"api/Order?apikey={_authStateService.ApiKey}", ct);
            return response ?? new List<OrderDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get orders");
            return new List<OrderDto>();
        }
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int masterId, CancellationToken ct = default)
    {
        if (!_authStateService.IsAuthenticated)
        {
            _logger.LogWarning("Attempted to get order without authentication");
            return null;
        }

        try
        {
            return await _httpClient.GetFromJsonAsync<OrderDto>($"api/Order/{masterId}?apikey={_authStateService.ApiKey}", ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get order {MasterId}", masterId);
            return null;
        }
    }

    public async Task<OrderDto?> CreateOrderAsync(CreateOrderDto order, CancellationToken ct = default)
    {
        if (!_authStateService.IsAuthenticated)
        {
            _logger.LogWarning("Attempted to create order without authentication");
            return null;
        }

        try
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Order?apikey={_authStateService.ApiKey}", order, ct);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<OrderDto>(ct);
            }

            _logger.LogWarning("Create order failed with status {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create order");
            return null;
        }
    }

    public async Task<bool> DeleteOrderAsync(int masterId, CancellationToken ct = default)
    {
        if (!_authStateService.IsAuthenticated)
        {
            _logger.LogWarning("Attempted to delete order without authentication");
            return false;
        }

        try
        {
            var response = await _httpClient.DeleteAsync($"api/Order/{masterId}?apikey={_authStateService.ApiKey}", ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete order {MasterId}", masterId);
            return false;
        }
    }

    public async Task<bool> DeleteOrderItemAsync(int itemId, CancellationToken ct = default)
    {
        if (!_authStateService.IsAuthenticated)
        {
            _logger.LogWarning("Attempted to delete order item without authentication");
            return false;
        }

        try
        {
            var response = await _httpClient.DeleteAsync($"api/Order/item/{itemId}?apikey={_authStateService.ApiKey}", ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete order item {ItemId}", itemId);
            return false;
        }
    }
}
