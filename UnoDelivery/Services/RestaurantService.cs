using System.Net.Http.Json;
using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Implementation of restaurant service using HttpClient
/// </summary>
public class RestaurantService : IRestaurantService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RestaurantService> _logger;

    public RestaurantService(HttpClient httpClient, ILogger<RestaurantService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<RestaurantDto>>("api/Restaurant", ct);
            return response ?? new List<RestaurantDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all restaurants");
            return new List<RestaurantDto>();
        }
    }

    public async Task<RestaurantDto?> GetRestaurantByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<RestaurantDto>($"api/Restaurant/{id}", ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get restaurant {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<MenuItemDto>> GetRestaurantMenuAsync(int restaurantId, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<MenuItemDto>>($"api/Restaurant/{restaurantId}/menu", ct);
            return response ?? new List<MenuItemDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get menu for restaurant {Id}", restaurantId);
            return new List<MenuItemDto>();
        }
    }

    public async Task<IEnumerable<MenuItemDto>> GetRestaurantMenuSortedAsync(int restaurantId, bool ascending = true, CancellationToken ct = default)
    {
        try
        {
            var sortOrder = ascending ? "asc" : "desc";
            var response = await _httpClient.GetFromJsonAsync<List<MenuItemDto>>($"api/Restaurant/{restaurantId}/menu?sortbyprice={sortOrder}", ct);
            return response ?? new List<MenuItemDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get sorted menu for restaurant {Id}", restaurantId);
            return new List<MenuItemDto>();
        }
    }

    public async Task<IEnumerable<MenuItemDto>> GetAllItemsAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<MenuItemDto>>("api/Restaurant/items", ct);
            return response ?? new List<MenuItemDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all items");
            return new List<MenuItemDto>();
        }
    }

    public async Task<IEnumerable<MenuItemDto>> SearchItemsAsync(string searchTerm, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<MenuItemDto>>($"api/Restaurant/items?name={Uri.EscapeDataString(searchTerm)}", ct);
            return response ?? new List<MenuItemDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search items with term {SearchTerm}", searchTerm);
            return new List<MenuItemDto>();
        }
    }

    public async Task<IEnumerable<RestaurantDto>> GetRestaurantsByCategoryAsync(string category, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<RestaurantDto>>($"api/Restaurant?category={Uri.EscapeDataString(category)}", ct);
            return response ?? new List<RestaurantDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get restaurants by category {Category}", category);
            return new List<RestaurantDto>();
        }
    }
}
