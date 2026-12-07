using System.Globalization;

namespace GamHubApp.Helpers
{
    public class BoolToBookmarkConveter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "FaSolid" : "FaRegular";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}
