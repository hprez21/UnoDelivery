namespace UnoDelivery.Presentation;

public partial record CreateAccountModel
{
    private readonly INavigator _navigator;

    public CreateAccountModel(INavigator navigator)
    {
        _navigator = navigator;
    }

    public IState<string> Name => State<string>.Value(this, () => string.Empty);
    public IState<string> Email => State<string>.Value(this, () => string.Empty);
    public IState<string> Password => State<string>.Value(this, () => string.Empty);

    public async Task CreateAccountCommand()
    {
        // Navigate to stores list page after account creation
        await _navigator.NavigateViewModelAsync<StoresModel>(this);
    }

    public async Task GoBackCommand()
    {
        // Navigate back to login page
        await _navigator.NavigateBackAsync(this);
    }
}
