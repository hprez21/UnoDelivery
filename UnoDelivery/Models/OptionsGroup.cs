namespace UnoDelivery.Models;

public class OptionsGroup : List<BaseOptionsItem>
{
    public string Name { get; set; } = string.Empty;
    public string Key => Name;  // For CollectionViewSource grouping

    public OptionsGroup(string name, List<BaseOptionsItem> subOptions) : base(subOptions)
    {
        Name = name;
    }
}
