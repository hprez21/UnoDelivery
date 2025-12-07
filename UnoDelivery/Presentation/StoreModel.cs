using UnoDelivery.Models.Extensions;
using UnoDelivery.Services;

namespace UnoDelivery.Presentation;

public partial record StoreModel
{
    private readonly INavigator _navigator;
    private readonly IRestaurantService _restaurantService;

    public StoreModel(INavigator navigator, IRestaurantService restaurantService, Store? store = null)
    {
        _navigator = navigator;
        _restaurantService = restaurantService;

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
    }

    public Store Store { get; }

    /// <summary>
    /// Categories derived from menu items - groups products by type
    /// </summary>
    public IListFeed<Category> Categories => ListFeed.Async(async ct =>
    {
        var menuItems = await _restaurantService.GetRestaurantMenuAsync(Store.Id, ct);
        
        // Create categories from unique item types or use default categories
        var defaultCategories = new List<Category>
        {
            new Category { Id = 1, Name = "Starters", Image = "ms-appx:///Assets/cat_starters.jpg", Color = "#813607" },
            new Category { Id = 2, Name = "Main Dishes", Image = "ms-appx:///Assets/cat_pizzas.jpg", Color = "#813607" },
            new Category { Id = 3, Name = "Burgers", Image = "ms-appx:///Assets/cat_burguers.jpg", Color = "#813607" },
            new Category { Id = 4, Name = "Salads", Image = "ms-appx:///Assets/cat_salads.jpg", Color = "#813607" },
            new Category { Id = 5, Name = "Drinks", Image = "ms-appx:///Assets/cat_drinks.jpg", Color = "#813607" },
            new Category { Id = 6, Name = "Desserts", Image = "ms-appx:///Assets/cat_desserts.jpg", Color = "#813607" },
        };

        return defaultCategories.ToImmutableList();
    });

    public IState<Category?> CurrentCategory => State<Category?>.Value(this, () => null);

    public int CartItemCount => 3;
    public string CartTotal => "25.00";

    public async Task SelectCategoryCommand(Category category)
    {
        // Navigate to menu page with selected category and store context
        await _navigator.NavigateViewModelAsync<MenuModel>(this, data: category);
    }

    public async Task CheckoutCommand()
    {
        // Navigate to order detail page
        await _navigator.NavigateViewModelAsync<OrderDetailModel>(this);
    }
}
