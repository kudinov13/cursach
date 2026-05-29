using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ConcertManagementApp.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string? imagePath = value as string;

            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                // Return placeholder image
                var placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
                if (File.Exists(placeholderPath))
                {
                    return new BitmapImage(new Uri(placeholderPath, UriKind.Absolute));
                }
                return null;
            }

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
