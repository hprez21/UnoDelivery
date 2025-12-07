using UnoDelivery.Services;

namespace UnoDelivery.Presentation;

public partial record CreateAccountModel
{
    private readonly INavigator _navigator;
    private readonly IUserService _userService;
    private readonly IAuthStateService _authStateService;

    public CreateAccountModel(INavigator navigator, IUserService userService, IAuthStateService authStateService)
    {
        _navigator = navigator;
        _userService = userService;
        _authStateService = authStateService;
    }

    public IState<string> Name => State<string>.Value(this, () => string.Empty);
    public IState<string> Email => State<string>.Value(this, () => string.Empty);
    public IState<string> Password => State<string>.Value(this, () => string.Empty);
    public IState<bool> IsCreating => State<bool>.Value(this, () => false);
    public IState<string> ErrorMessage => State<string>.Value(this, () => string.Empty);

    public async ValueTask CreateAccountCommand(CancellationToken ct)
    {
        await IsCreating.Set(true, ct);
        await ErrorMessage.Set(string.Empty, ct);

        try
        {
            var name = await Name;
            var email = await Email;
            var password = await Password;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await ErrorMessage.Set("Please fill in all fields.", ct);
                return;
            }

            var user = await _userService.RegisterAsync(name, email, password, ct);

            if (user != null && !string.IsNullOrEmpty(user.ApiKey))
            {
                _authStateService.SetAuthentication(user.ApiKey, email);
                // Navigate to stores list page after account creation
                await _navigator.NavigateViewModelAsync<StoresModel>(this);
            }
            else
            {
                await ErrorMessage.Set("Registration failed. Please try again.", ct);
            }
        }
        catch (Exception)
        {
            await ErrorMessage.Set("Registration failed. Please check your connection and try again.", ct);
        }
        finally
        {
            await IsCreating.Set(false, ct);
        }
    }

    public async Task GoBackCommand()
    {
        // Navigate back to login page
        await _navigator.NavigateBackAsync(this);
    }
}
