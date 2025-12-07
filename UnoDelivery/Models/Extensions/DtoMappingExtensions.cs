using UnoDelivery.Models.Dtos;

namespace UnoDelivery.Models.Extensions;

/// <summary>
/// Extension methods for mapping DTOs to domain models
/// </summary>
public static class DtoMappingExtensions
{
    /// <summary>
    /// Maps a RestaurantDto to a Store model
    /// </summary>
    public static Store ToStore(this RestaurantDto dto)
    {
        // Use API image URL if available, otherwise fallback to local assets
        var headerImage = !string.IsNullOrWhiteSpace(dto.Image) 
            ? dto.Image 
            : $"ms-appx:///Assets/header{(dto.Id % 5) + 1}.jpg";
        
        // Use API image for logo as well (scaled), or fallback to local assets
        var logoImage = !string.IsNullOrWhiteSpace(dto.Image) 
            ? dto.Image 
            : $"ms-appx:///Assets/logo{(dto.Id % 5) + 1}.jpg";

        return new Store
        {
            Id = dto.Id,
            Name = dto.Name,
            Header = headerImage,
            Logo = logoImage,
            DeliveryTime = "30 - 45 mins",
            Minimum = 50,
            ServiceFee = 10,
            Rating = 4.5
        };
    }

    /// <summary>
    /// Maps a list of RestaurantDto to a list of Store models
    /// </summary>
    public static List<Store> ToStores(this IEnumerable<RestaurantDto> dtos)
    {
        return dtos.Select(dto => dto.ToStore()).ToList();
    }

    /// <summary>
    /// Maps a MenuItemDto to a Product model
    /// </summary>
    public static Product ToProduct(this MenuItemDto dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Image = !string.IsNullOrEmpty(dto.Image) ? dto.Image : GetDefaultProductImage(dto.Name),
            Quantity = 1
        };
    }

    /// <summary>
    /// Maps a list of MenuItemDto to a list of Product models
    /// </summary>
    public static List<Product> ToProducts(this IEnumerable<MenuItemDto> dtos)
    {
        return dtos.Select(dto => dto.ToProduct()).ToList();
    }

    /// <summary>
    /// Gets a default product image based on product name
    /// </summary>
    private static string GetDefaultProductImage(string productName)
    {
        var name = productName.ToLowerInvariant();
        
        if (name.Contains("pizza")) return "ms-appx:///Assets/pepperoni.jpg";
        if (name.Contains("burger") || name.Contains("hamburger")) return "ms-appx:///Assets/hamburguer.jpg";
        if (name.Contains("salad")) return "ms-appx:///Assets/salad.jpg";
        if (name.Contains("coffee")) return "ms-appx:///Assets/coffee.jpg";
        if (name.Contains("soda") || name.Contains("drink")) return "ms-appx:///Assets/soda.jpg";
        if (name.Contains("cake") || name.Contains("dessert")) return "ms-appx:///Assets/cake.jpg";
        if (name.Contains("waffle")) return "ms-appx:///Assets/waffles.jpg";
        if (name.Contains("pancake")) return "ms-appx:///Assets/pancakes.jpg";
        if (name.Contains("pasta") || name.Contains("spaghetti")) return "ms-appx:///Assets/spaguetti.jpg";
        if (name.Contains("lobster") || name.Contains("seafood")) return "ms-appx:///Assets/lobster.jpg";

        return "ms-appx:///Assets/pepperoni.jpg";
    }

    /// <summary>
    /// Creates a category from a restaurant type
    /// </summary>
    public static Category ToCategory(this string restaurantType, int id)
    {
        var colors = new[] { "#a393bf", "#ef7b45", "#42443e", "#ed474a", "#cfd11a", "#e6f8b2" };
        var images = new[] 
        { 
            "ms-appx:///Assets/cat_starters.jpg",
            "ms-appx:///Assets/cat_pizzas.jpg", 
            "ms-appx:///Assets/cat_burguers.jpg",
            "ms-appx:///Assets/cat_salads.jpg",
            "ms-appx:///Assets/cat_drinks.jpg",
            "ms-appx:///Assets/cat_desserts.jpg"
        };

        return new Category
        {
            Id = id,
            Name = restaurantType,
            Image = images[(id - 1) % images.Length],
            Color = colors[(id - 1) % colors.Length]
        };
    }
}
