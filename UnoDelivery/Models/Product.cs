using UnoDelivery.Enums;

namespace UnoDelivery.Models;

public class Product
{
    public int Id { get; set; }
    public string Image { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Quantity { get; set; }
    public EnumRule Rule { get; set; }
    public List<Ingredient> Ingredients { get; set; } = new();
    public List<Extra> Extras { get; set; } = new();
}
