using System.Text.Json.Serialization;

namespace UnoDelivery.Models.Dtos;

/// <summary>
/// DTO representing a menu item from the API
/// </summary>
public class MenuItemDto
{
    [JsonPropertyName("itemId")]
    public int Id { get; set; }

    [JsonPropertyName("itemName")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("itemDescription")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("itemPrice")]
    public double Price { get; set; }

    [JsonPropertyName("imageUrl")]
    public string Image { get; set; } = string.Empty;

    [JsonPropertyName("restaurantId")]
    public int RestaurantId { get; set; }
}
