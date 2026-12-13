using System;
using System.Globalization;
using System.Windows.Data;

namespace ShoeStoreApp.Classes
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string photoName = value as string;

            if (string.IsNullOrWhiteSpace(photoName))
                return "/Images/picture.png";

            return $"/Images/{photoName}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}