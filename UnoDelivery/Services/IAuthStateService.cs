namespace UnoDelivery.Services;

/// <summary>
/// Service interface for managing authentication state
/// </summary>
public interface IAuthStateService
{
    /// <summary>
    /// Gets the current API key
    /// </summary>
    string? ApiKey { get; }

    /// <summary>
    /// Gets whether the user is authenticated
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Gets the current user's email
    /// </summary>
    string? UserEmail { get; }

    /// <summary>
    /// Sets the authentication state after login
    /// </summary>
    void SetAuthentication(string apiKey, string email);

    /// <summary>
    /// Clears the authentication state (logout)
    /// </summary>
    void ClearAuthentication();
}
