using System.Text.Json.Serialization;

namespace UnoDelivery.Models.Dtos;

/// <summary>
/// DTO representing a master order from the API
/// </summary>
public class OrderDto
{
    [JsonPropertyName("masterId")]
    public int MasterId { get; set; }

    [JsonPropertyName("restaurantId")]
    public int RestaurantId { get; set; }

    [JsonPropertyName("restaurantName")]
    public string RestaurantName { get; set; } = string.Empty;

    [JsonPropertyName("orderDate")]
    public DateTime OrderDate { get; set; }

    [JsonPropertyName("items")]
    public List<OrderItemDto> Items { get; set; } = new();

    [JsonPropertyName("total")]
    public double Total { get; set; }
}

/// <summary>
/// DTO representing an order item from the API
/// </summary>
public class OrderItemDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("masterId")]
    public int MasterId { get; set; }

    [JsonPropertyName("itemId")]
    public int ItemId { get; set; }

    [JsonPropertyName("itemName")]
    public string ItemName { get; set; } = string.Empty;

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("unitPrice")]
    public double UnitPrice { get; set; }

    [JsonPropertyName("totalPrice")]
    public double TotalPrice { get; set; }
}

/// <summary>
/// DTO for creating a new order
/// </summary>
public class CreateOrderDto
{
    [JsonPropertyName("restaurantId")]
    public int RestaurantId { get; set; }

    [JsonPropertyName("items")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for creating an order item
/// </summary>
public class CreateOrderItemDto
{
    [JsonPropertyName("itemId")]
    public int ItemId { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}
