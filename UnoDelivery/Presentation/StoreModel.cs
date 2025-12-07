namespace UnoDelivery.Presentation;

public partial record StoreModel
{
    private readonly INavigator _navigator;

    public StoreModel(INavigator navigator, Store? store = null)
    {
        _navigator = navigator;

        Store = store ?? new Store
        {
            Id = 1,
            Header = "ms-appx:///Assets/header1.jpg",
            Logo = "ms-appx:///Assets/logo1.jpg",
            Name = "Maugly",
            DeliveryTime = "30 - 40 mins",
            Minimum = 150,
            ServiceFee = 10,
            Rating = 4.5
        };

        Categories = new List<Category>
        {
            new Category { Id = 1, Name = "Starters", Image = "ms-appx:///Assets/cat_starters.jpg", Color = "#813607" },
            new Category { Id = 2, Name = "Pizzas", Image = "ms-appx:///Assets/cat_pizzas.jpg", Color = "#813607" },
            new Category { Id = 3, Name = "Burgers", Image = "ms-appx:///Assets/cat_burguers.jpg", Color = "#813607" },
            new Category { Id = 4, Name = "Salads", Image = "ms-appx:///Assets/cat_salads.jpg", Color = "#813607" },
            new Category { Id = 5, Name = "Drinks", Image = "ms-appx:///Assets/cat_drinks.jpg", Color = "#813607" },
            new Category { Id = 6, Name = "Desserts", Image = "ms-appx:///Assets/cat_desserts.jpg", Color = "#813607" },
        };
    }

    public Store Store { get; }
    public List<Category> Categories { get; }

    public IState<Category?> CurrentCategory => State<Category?>.Value(this, () => null);

    public int CartItemCount => 3;
    public string CartTotal => "25.00";

    public async Task SelectCategoryCommand(Category category)
    {
        // Navigate to menu page with selected category
        await _navigator.NavigateViewModelAsync<MenuModel>(this, data: category);
    }

    public async Task CheckoutCommand()
    {
        // Navigate to order detail page
        await _navigator.NavigateViewModelAsync<OrderDetailModel>(this);
    }
}
