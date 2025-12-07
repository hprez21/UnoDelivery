using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Service interface for order-related API operations
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Gets all orders for the authenticated user
    /// </summary>
    Task<IEnumerable<OrderDto>> GetOrdersAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets order details by master ID
    /// </summary>
    Task<OrderDto?> GetOrderByIdAsync(int masterId, CancellationToken ct = default);

    /// <summary>
    /// Creates a new order
    /// </summary>
    Task<OrderDto?> CreateOrderAsync(CreateOrderDto order, CancellationToken ct = default);

    /// <summary>
    /// Deletes a master order
    /// </summary>
    Task<bool> DeleteOrderAsync(int masterId, CancellationToken ct = default);

    /// <summary>
    /// Deletes a single order item
    /// </summary>
    Task<bool> DeleteOrderItemAsync(int itemId, CancellationToken ct = default);
}
