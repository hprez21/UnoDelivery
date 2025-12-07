namespace UnoDelivery.Presentation;

public partial record AddAddressModel(INavigator Navigator)
{
    public IState<string> SearchLocation => State<string>.Value(this, () => string.Empty);
    public IState<string> ExactAddress => State<string>.Value(this, () => string.Empty);
    public IState<string> AddressReference => State<string>.Value(this, () => string.Empty);

    public async ValueTask SaveAddressCommand()
    {
        // In a real app, you would save the address to a data store
        // For now, just navigate back to the previous page
        await Navigator.NavigateBackAsync(this);
    }
}
