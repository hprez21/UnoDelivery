using UnoDelivery.Models;
using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Service interface for restaurant-related API operations
/// </summary>
public interface IRestaurantService
{
    /// <summary>
    /// Gets all restaurants
    /// </summary>
    Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets a restaurant by ID
    /// </summary>
    Task<RestaurantDto?> GetRestaurantByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Gets the menu for a specific restaurant
    /// </summary>
    Task<IEnumerable<MenuItemDto>> GetRestaurantMenuAsync(int restaurantId, CancellationToken ct = default);

    /// <summary>
    /// Gets the menu for a specific restaurant, sorted by price
    /// </summary>
    Task<IEnumerable<MenuItemDto>> GetRestaurantMenuSortedAsync(int restaurantId, bool ascending = true, CancellationToken ct = default);

    /// <summary>
    /// Gets all menu items across all restaurants
    /// </summary>
    Task<IEnumerable<MenuItemDto>> GetAllItemsAsync(CancellationToken ct = default);

    /// <summary>
    /// Searches for menu items by name
    /// </summary>
    Task<IEnumerable<MenuItemDto>> SearchItemsAsync(string searchTerm, CancellationToken ct = default);

    /// <summary>
    /// Filters restaurants by category/type
    /// </summary>
    Task<IEnumerable<RestaurantDto>> GetRestaurantsByCategoryAsync(string category, CancellationToken ct = default);
}
