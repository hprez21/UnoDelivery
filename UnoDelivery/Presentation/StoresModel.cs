using UnoDelivery.Models.Extensions;
using UnoDelivery.Services;

namespace UnoDelivery.Presentation;

public partial record StoresModel
{
    private readonly INavigator _navigator;
    private readonly IRestaurantService _restaurantService;

    public StoresModel(INavigator navigator, IRestaurantService restaurantService)
    {
        _navigator = navigator;
        _restaurantService = restaurantService;

        Addresses = new List<string>
        {
            "1888 Armbrester Drive",
            "722 Illinois Avenue",
            "3435 Settlers Lane",
            "510 Alexander Drive",
            "1030 Burton Avenue",
            "3672 Cooks Mine Road",
            "4366 Rockwell Lane"
        };
    }

    public IListFeed<Store> Stores => ListFeed.Async(async ct =>
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync(ct);
        return restaurants.ToStores().ToImmutableList();
    });

    public List<string> Addresses { get; }

    public IState<string> CurrentAddress => State<string>.Value(this, () => "1888 Armbrester Drive");
    public IState<string> SelectedAddress => State<string>.Value(this, () => string.Empty);
    public IState<string> SearchQuery => State<string>.Value(this, () => string.Empty);

    public async Task SelectStoreCommand(Store store)
    {
        await _navigator.NavigateViewModelAsync<StoreModel>(this, data: store);
    }

    public async Task SelectAddressCommand()
    {
        var selected = await SelectedAddress;
        if (!string.IsNullOrEmpty(selected))
        {
            await CurrentAddress.Set(selected, CancellationToken.None);
        }
    }

    public async Task AddAddressCommand()
    {
        // Navigate to add address page
        await _navigator.NavigateViewModelAsync<AddAddressModel>(this);
    }
}
