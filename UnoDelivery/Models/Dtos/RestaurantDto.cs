using System.Text.Json.Serialization;

namespace UnoDelivery.Models.Dtos;

/// <summary>
/// DTO representing a restaurant from the API
/// </summary>
public class RestaurantDto
{
    [JsonPropertyName("restaurantId")]
    public int Id { get; set; }

    [JsonPropertyName("restaurantName")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("imageUrl")]
    public string Image { get; set; } = string.Empty;

    [JsonPropertyName("parkingLot")]
    public bool ParkingLot { get; set; }
}
