using System.Net.Http.Json;
using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Implementation of user service using HttpClient
/// </summary>
public class UserService : IUserService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UserService> _logger;

    public UserService(HttpClient httpClient, ILogger<UserService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"api/User/getusercode?UserEmail={Uri.EscapeDataString(email)}&Password={Uri.EscapeDataString(password)}", 
                ct);

            if (response.IsSuccessStatusCode)
            {
                var apiKey = await response.Content.ReadAsStringAsync(ct);
                // Remove quotes if present
                return apiKey?.Trim('"');
            }

            _logger.LogWarning("Login failed for user {Email} with status {StatusCode}", email, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to login user {Email}", email);
            return null;
        }
    }

    public async Task<UserDto?> RegisterAsync(string name, string email, string password, CancellationToken ct = default)
    {
        try
        {
            var registerDto = new RegisterUserDto
            {
                Name = name,
                UserEmail = email,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("api/User/register", registerDto, ct);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserDto>(ct);
            }

            _logger.LogWarning("Registration failed for user {Email} with status {StatusCode}", email, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to register user {Email}", email);
            return null;
        }
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<UserDto>>("api/User", ct);
            return response ?? new List<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all users");
            return new List<UserDto>();
        }
    }
}
