using UnoDelivery.Services;

namespace UnoDelivery.Presentation;

public partial record HomeModel
{
    private readonly INavigator _navigator;
    private readonly IUserService _userService;
    private readonly IAuthStateService _authStateService;

    public HomeModel(INavigator navigator, IUserService userService, IAuthStateService authStateService)
    {
        _navigator = navigator;
        _userService = userService;
        _authStateService = authStateService;
    }

    public IState<string> Email => State<string>.Value(this, () => "dotnetbot@unodelivery.com");
    public IState<string> Password => State<string>.Value(this, () => "12345");
    public IState<bool> IsLoggingIn => State<bool>.Value(this, () => false);
    public IState<string> ErrorMessage => State<string>.Value(this, () => string.Empty);

    public async ValueTask LoginCommand(CancellationToken ct)
    {
        await IsLoggingIn.Set(true, ct);
        await ErrorMessage.Set(string.Empty, ct);

        try
        {
            var email = await Email ?? string.Empty;
            var password = await Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await ErrorMessage.Set("Please enter both email and password.", ct);
                return;
            }

            var apiKey = await _userService.LoginAsync(email, password, ct);

            if (!string.IsNullOrEmpty(apiKey))
            {
                _authStateService.SetAuthentication(apiKey, email);
                // Navigate to stores list page after login
                await _navigator.NavigateViewModelAsync<StoresModel>(this);
            }
            else
            {
                // API login failed - for demo purposes, navigate anyway to show restaurant data
                // In production, we would show an error and not navigate
                await ErrorMessage.Set("Login failed. Continuing in demo mode...", ct);
                await Task.Delay(1000, ct);
                await _navigator.NavigateViewModelAsync<StoresModel>(this);
            }
        }
        catch (Exception)
        {
            await ErrorMessage.Set("Login failed. Please check your connection and try again.", ct);
        }
        finally
        {
            await IsLoggingIn.Set(false, ct);
        }
    }

    public async Task CreateAccountCommand()
    {
        // Navigate to create account page
        await _navigator.NavigateViewModelAsync<CreateAccountModel>(this);
    }
}
