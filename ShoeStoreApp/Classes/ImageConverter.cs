using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ShoeStoreApp.Classes
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string photoName = value as string;

            // Если фото не указано — показываем заглушку из ресурсов
            if (string.IsNullOrWhiteSpace(photoName))
                return "/Images/picture.png";

            // 1. Если это полный путь к файлу (например, C:\...\photo.jpg)
            if (File.Exists(photoName))
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(photoName, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                return bmp;
            }

            // 2. Если файл лежит в папке Images рядом с exe (скопирован при выборе из проводника)
            string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", photoName);
            if (File.Exists(localPath))
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(localPath, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                return bmp;
            }

            // 3. Иначе берем стандартный ресурс проекта (/Images/9.jpg и т.д.)
            return $"/Images/{photoName}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}