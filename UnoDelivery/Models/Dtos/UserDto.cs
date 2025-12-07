using System.Text.Json.Serialization;

namespace UnoDelivery.Models.Dtos;

/// <summary>
/// DTO representing a user from the API
/// </summary>
public class UserDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("apiKey")]
    public string ApiKey { get; set; } = string.Empty;
}

/// <summary>
/// DTO for user registration request
/// </summary>
public class RegisterUserDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO for API key response
/// </summary>
public class ApiKeyResponseDto
{
    [JsonPropertyName("apiKey")]
    public string ApiKey { get; set; } = string.Empty;
}
