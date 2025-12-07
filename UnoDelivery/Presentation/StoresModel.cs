namespace UnoDelivery.Presentation;

public partial record StoresModel
{
    private readonly INavigator _navigator;

    public StoresModel(INavigator navigator)
    {
        _navigator = navigator;

        Stores = new List<Store>
        {
            new Store
            {
                Id = 1,
                Header = "ms-appx:///Assets/header1.jpg",
                Logo = "ms-appx:///Assets/logo1.jpg",
                Name = "Maugly",
                DeliveryTime = "30 - 40 mins",
                Minimum = 50,
                ServiceFee = 10,
                Rating = 4.5
            },
            new Store
            {
                Id = 2,
                Header = "ms-appx:///Assets/header2.jpg",
                Logo = "ms-appx:///Assets/logo2.jpg",
                Name = "Tacos Deliciosos",
                DeliveryTime = "1 - 3 hours",
                Minimum = 150,
                ServiceFee = 5,
                Rating = 4.8
            },
            new Store
            {
                Id = 3,
                Header = "ms-appx:///Assets/header3.jpg",
                Logo = "ms-appx:///Assets/logo3.jpg",
                Name = "Burgermania",
                DeliveryTime = "15 - 30 mins",
                Minimum = 250,
                ServiceFee = 0,
                Rating = 4.3
            },
            new Store
            {
                Id = 4,
                Header = "ms-appx:///Assets/header4.jpg",
                Logo = "ms-appx:///Assets/logo4.jpg",
                Name = "Captain Uno",
                DeliveryTime = "25 - 40 mins",
                Minimum = 100,
                ServiceFee = 25,
                Rating = 4.6
            },
            new Store
            {
                Id = 5,
                Header = "ms-appx:///Assets/header5.jpg",
                Logo = "ms-appx:///Assets/logo5.jpg",
                Name = "Uno's Kitchen",
                DeliveryTime = "45 - 60 mins",
                Minimum = 5,
                ServiceFee = 18,
                Rating = 4.3
            },
        };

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

    public List<Store> Stores { get; }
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
