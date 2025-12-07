using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Services;

/// <summary>
/// Service interface for user-related API operations
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Authenticates a user and retrieves their API key
    /// </summary>
    Task<string?> LoginAsync(string email, string password, CancellationToken ct = default);

    /// <summary>
    /// Registers a new user
    /// </summary>
    Task<UserDto?> RegisterAsync(string name, string email, string password, CancellationToken ct = default);

    /// <summary>
    /// Gets all users (for debugging/testing)
    /// </summary>
    Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken ct = default);
}
