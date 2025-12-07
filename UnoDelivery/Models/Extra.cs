namespace UnoDelivery.Models;

public class Extra
{
    public List<Option> Options { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public int Min { get; set; }
    public int Max { get; set; }
}
