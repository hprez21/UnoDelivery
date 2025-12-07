namespace UnoDelivery.Models;

public class Ingredient : BaseOptionsItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }
}
