namespace UnoDelivery.Presentation;

public partial record PaymentModel
{
    private readonly INavigator _navigator;

    public PaymentModel(INavigator navigator)
    {
        _navigator = navigator;
    }

    public List<string> Cards { get; } = new()
    {
        "**** **** **** 8723",
        "**** **** **** 2749",
        "**** **** **** 3392"
    };

    public string Total => "258.99";

    public IState<bool> IsProcessing => State<bool>.Value(this, () => false);

    public void AddCardCommand()
    {
        // Add new card logic
    }

    public async ValueTask PayNowCommand(CancellationToken ct)
    {
        // Show payment animation
        await IsProcessing.Set(true, ct);

        // Wait for animation
        await Task.Delay(3000, ct);

        // Navigate back to stores (this clears the stack)
        await _navigator.NavigateViewModelAsync<StoresModel>(this, qualifier: Qualifiers.ClearBackStack);
    }
}
