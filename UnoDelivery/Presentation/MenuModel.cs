namespace UnoDelivery.Presentation;

public partial record MenuModel
{
    private readonly INavigator _navigator;
    private readonly Category? _selectedCategory;

    public MenuModel(INavigator navigator, Category? category = null)
    {
        _navigator = navigator;
        _selectedCategory = category;

        Categories = new List<Category>
        {
            new Category { Id = 1, Name = "Starters", Image = "ms-appx:///Assets/cat_starters.jpg", Color = "#a393bf" },
            new Category { Id = 2, Name = "Pizzas", Image = "ms-appx:///Assets/cat_pizzas.jpg", Color = "#ef7b45" },
            new Category { Id = 3, Name = "Burgers", Image = "ms-appx:///Assets/cat_burguers.jpg", Color = "#42443e" },
            new Category { Id = 4, Name = "Salads", Image = "ms-appx:///Assets/cat_salads.jpg", Color = "#ed474a" },
            new Category { Id = 5, Name = "Drinks", Image = "ms-appx:///Assets/cat_drinks.jpg", Color = "#cfd11a" },
            new Category { Id = 6, Name = "Desserts", Image = "ms-appx:///Assets/cat_desserts.jpg", Color = "#e6f8b2" },
        };

        MenuItems = new List<Product>
        {
            new Product { Id = 1, Name = "Pepperoni Pizza", Image = "ms-appx:///Assets/pepperoni.jpg", Description = "A classic pepperoni pizza with a crispy crust and melty cheese.", Price = 12.72 },
            new Product { Id = 2, Name = "Spaguetti", Image = "ms-appx:///Assets/spaguetti.jpg", Description = "A classic Italian pasta dish made with a tomato sauce and ground beef.", Price = 15 },
            new Product { Id = 3, Name = "Pancakes", Image = "ms-appx:///Assets/pancakes.jpg", Description = "A stack of delicious pancakes, made with love.", Price = 9.99 },
            new Product { Id = 4, Name = "Waffles", Image = "ms-appx:///Assets/waffles.jpg", Description = "Warm and fluffy waffles topped with your choice of fruit, whipped cream, or maple syrup.", Price = 11 },
            new Product { Id = 5, Name = "Coffee", Image = "ms-appx:///Assets/coffee.jpg", Description = "A rich and flavorful coffee that is perfect for any time of day.", Price = 3 },
            new Product { Id = 6, Name = "Cake", Image = "ms-appx:///Assets/cake.jpg", Description = "A delicious cake made from scratch with the freshest ingredients.", Price = 7.5 },
            new Product { Id = 7, Name = "Hamburger", Image = "ms-appx:///Assets/hamburguer.jpg", Description = "Enjoy a delicious hamburger made with fresh, ground beef and topped with your choice of condiments.", Price = 20 },
            new Product { Id = 8, Name = "Soda", Image = "ms-appx:///Assets/soda.jpg", Description = "Drink up! Our delicious soda is the perfect thirst-quencher.", Price = 3 },
            new Product { Id = 9, Name = "Caesar's Salad", Image = "ms-appx:///Assets/salad.jpg", Description = "A classic Caesar salad with chopped Romaine lettuce and croutons, tossed in our homemade Caesar dressing.", Price = 13 },
            new Product { Id = 10, Name = "Lobster", Image = "ms-appx:///Assets/lobster.jpg", Description = "Fresh lobster, poached and served chilled with drawn butter.", Price = 35 }
        };
    }

    public string CategoryName => _selectedCategory?.Name ?? "Menu";
    public List<Category> Categories { get; }
    public List<Product> MenuItems { get; }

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
