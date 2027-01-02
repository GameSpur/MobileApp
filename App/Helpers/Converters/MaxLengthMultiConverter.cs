
using System.Globalization;

namespace GamHubApp.Helpers;

public class MaxLengthMultiConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values[0] is not string text || values[1] is not int maxLength)
            return string.Empty;

        if (text.Length > maxLength)
            return text.Substring(0, maxLength) + "...";

        return text;
    }


    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        return [];
    }
}
