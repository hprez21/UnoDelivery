using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace UnoDelivery.Converters;

public class StringToColorConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is string colorString && !string.IsNullOrEmpty(colorString))
        {
            // Handle both #RRGGBB (6 chars) and #AARRGGBB (8 chars) formats
            if (colorString.Length == 7) // #RRGGBB format
            {
                var color = ColorHelper.FromArgb(
                    255, // Full opacity
                    System.Convert.ToByte(colorString.Substring(1, 2), 16),
                    System.Convert.ToByte(colorString.Substring(3, 2), 16),
                    System.Convert.ToByte(colorString.Substring(5, 2), 16));

                return new SolidColorBrush(color);
            }
            else if (colorString.Length == 9) // #AARRGGBB format
            {
                var color = ColorHelper.FromArgb(
                    System.Convert.ToByte(colorString.Substring(1, 2), 16),
                    System.Convert.ToByte(colorString.Substring(3, 2), 16),
                    System.Convert.ToByte(colorString.Substring(5, 2), 16),
                    System.Convert.ToByte(colorString.Substring(7, 2), 16));

                return new SolidColorBrush(color);
            }
        }

        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
