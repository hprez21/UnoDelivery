namespace UnoDelivery.Services;

/// <summary>
/// Implementation of authentication state management
/// </summary>
public class AuthStateService : IAuthStateService
{
    public string? ApiKey { get; private set; }
    public string? UserEmail { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(ApiKey);

    public void SetAuthentication(string apiKey, string email)
    {
        ApiKey = apiKey;
        UserEmail = email;
    }

    public void ClearAuthentication()
    {
        ApiKey = null;
        UserEmail = null;
    }
}
