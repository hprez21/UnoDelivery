using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace UnoDelivery.Selectors;

public class ProductDataTemplateSelector : DataTemplateSelector
{
    public DataTemplate? CheckOptionTemplate { get; set; }
    public DataTemplate? RadioOptionTemplate { get; set; }

    protected override DataTemplate? SelectTemplateCore(object item)
    {
        if (item is BaseOptionsItem optionsItem)
        {
            return optionsItem.Rule switch
            {
                EnumRule.None => CheckOptionTemplate,
                EnumRule.Min0_Max1 => CheckOptionTemplate,
                EnumRule.Min1_Max1 => RadioOptionTemplate,
                EnumRule.Max => RadioOptionTemplate,
                _ => null
            };
        }

        return null;
    }

    protected override DataTemplate? SelectTemplateCore(object item, DependencyObject container)
    {
        return SelectTemplateCore(item);
    }
}
