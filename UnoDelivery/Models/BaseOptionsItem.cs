using UnoDelivery.Enums;

namespace UnoDelivery.Models;

public class BaseOptionsItem
{
    public int Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public EnumRule Rule { get; set; }
    public bool IsSelected { get; set; }
    public double Price { get; set; }
}
