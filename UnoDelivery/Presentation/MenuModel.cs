using UnoDelivery.Models.Extensions;
using UnoDelivery.Services;

namespace UnoDelivery.Presentation;

public partial record MenuModel
{
    private readonly INavigator _navigator;
    private readonly IRestaurantService _restaurantService;
    private readonly Category? _selectedCategory;

    public MenuModel(INavigator navigator, IRestaurantService restaurantService, Category? category = null)
    {
        _navigator = navigator;
        _restaurantService = restaurantService;
        _selectedCategory = category;
    }

    public string CategoryName => _selectedCategory?.Name ?? "Menu";

    /// <summary>
    /// Categories for filtering menu items
    /// </summary>
    public IListFeed<Category> Categories => ListFeed.Async(async ct =>
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Starters", Image = "ms-appx:///Assets/cat_starters.jpg", Color = "#a393bf" },
            new Category { Id = 2, Name = "Pizzas", Image = "ms-appx:///Assets/cat_pizzas.jpg", Color = "#ef7b45" },
            new Category { Id = 3, Name = "Burgers", Image = "ms-appx:///Assets/cat_burguers.jpg", Color = "#42443e" },
            new Category { Id = 4, Name = "Salads", Image = "ms-appx:///Assets/cat_salads.jpg", Color = "#ed474a" },
            new Category { Id = 5, Name = "Drinks", Image = "ms-appx:///Assets/cat_drinks.jpg", Color = "#cfd11a" },
            new Category { Id = 6, Name = "Desserts", Image = "ms-appx:///Assets/cat_desserts.jpg", Color = "#e6f8b2" },
        };

        return categories.ToImmutableList();
    });

    /// <summary>
    /// Menu items fetched from API
    /// </summary>
    public IListFeed<Product> MenuItems => ListFeed.Async(async ct =>
    {
        // Fetch all items from the API
        var items = await _restaurantService.GetAllItemsAsync(ct);
        return items.ToProducts().ToImmutableList();
    });

    public int CartItemCount => 3;
    public string CartTotal => "25.00";

    public async Task SelectCategoryCommand(Category category)
    {
        // Navigate to same page with different category filter
        await _navigator.NavigateViewModelAsync<MenuModel>(this, data: category);
    }

    public async Task SelectProductCommand(Product product)
    {
        // Navigate to product detail page
        await _navigator.NavigateViewModelAsync<ProductModel>(this, data: product);
    }

    public async Task CheckoutCommand()
    {
        // Navigate to order detail page
        await _navigator.NavigateViewModelAsync<OrderDetailModel>(this);
    }
}
