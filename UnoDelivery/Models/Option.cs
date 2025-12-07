namespace UnoDelivery.Models;

public class Option
{
    public string Name { get; set; } = string.Empty;
    public List<Suboption> Suboptions { get; set; } = new();
    public int Min { get; set; }
    public int Max { get; set; }
}
