namespace UnoDelivery.Presentation;

public partial record HomeModel
{
    private readonly INavigator _navigator;

    public HomeModel(INavigator navigator)
    {
        _navigator = navigator;
    }

    public IState<string> Email => State<string>.Value(this, () => "dotnetbot@unodelivery.com");
    public IState<string> Password => State<string>.Value(this, () => "12345");

    public async Task LoginCommand()
    {
        // Navigate to stores list page after login
        await _navigator.NavigateViewModelAsync<StoresModel>(this);
    }

    public async Task CreateAccountCommand()
    {
        // Navigate to create account page
        await _navigator.NavigateViewModelAsync<CreateAccountModel>(this);
    }
}
