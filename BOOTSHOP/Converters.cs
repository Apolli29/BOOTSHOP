using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BOOTSHOP
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string path = value as string;

            if (string.IsNullOrWhiteSpace(path))
                return new BitmapImage(new Uri("/images/picture.png", UriKind.Relative));

            string fileName = Path.GetFileName(path.Replace('/', '\\'));

            string fullPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "images",
                fileName
            );

            if (File.Exists(fullPath))
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri(fullPath, UriKind.Absolute);
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.EndInit();
                return img;
            }

            try
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("/images/" + fileName, UriKind.Relative);
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.EndInit();
                return img;
            }
            catch
            {
                return new BitmapImage(new Uri("/images/picture.png", UriKind.Relative));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DiscountToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Collapsed;
            decimal discount = System.Convert.ToDecimal(value);
            return discount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class FinalPriceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var product = value as Products;
            if (product == null) return "0 руб.";

            decimal price = product.Price;
            decimal discount = product.Discounts?.DiscountPrice ?? 0;

            if (discount > 0)
            {
                decimal finalPrice = price - (price * discount / 100);
                return finalPrice.ToString("0.00") + " руб.";
            }
            return price.ToString("0.00") + " руб.";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CardBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var product = value as Products;
            if (product == null) return new SolidColorBrush(Colors.White);

            if (product.StockQuantity == 0)
                return new SolidColorBrush(Colors.LightBlue);

            if (product.Discounts != null && product.Discounts.DiscountPrice > 15)
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));

            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}