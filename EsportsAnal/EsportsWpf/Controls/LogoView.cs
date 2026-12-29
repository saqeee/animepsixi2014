using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace EsportsWpf.Controls
{
    /// <summary>Показывает логотип команды или заглушку</summary>
    public sealed class LogoView : Grid
    {
        private readonly Image _image = new() { Stretch = System.Windows.Media.Stretch.Uniform };
        private readonly TextBlock _placeholder = new()
        {
            FontSize = 36,
            FontWeight = FontWeights.Bold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = System.Windows.Media.Brushes.Gray
        };
        private string? _logoPath;

        /// <summary>Путь к файлу логотипа</summary>
        public string? LogoPath
        {
            get => _logoPath;
            set
            {
                _logoPath = value;
                UpdateLogo();
            }
        }

        /// <summary>Создает элемент отображения логотипа</summary>
        public LogoView()
        {
            Children.Add(_image);
            Children.Add(_placeholder);
            DataContextChanged += (_, e) =>
            {
                if (e.NewValue is string path)
                    LogoPath = path;
                else
                    LogoPath = null;
            };
            UpdateLogo();
        }

        private void UpdateLogo()
        {
            _image.Source = null;
            _image.Visibility = Visibility.Collapsed;
            _placeholder.Visibility = Visibility.Visible;

            if (string.IsNullOrWhiteSpace(_logoPath))
            {
                _placeholder.Text = "?";
                return;
            }

            string fullPath;
            try
            {
                fullPath = Path.Combine(AppContext.BaseDirectory, _logoPath);
            }
            catch (Exception)
            {
                _placeholder.Text = "!";
                return;
            }

            if (!File.Exists(fullPath))
            {
                _placeholder.Text = "?";
                return;
            }

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fullPath);
                bitmap.EndInit();
                bitmap.Freeze();
                _image.Source = bitmap;
                _image.Visibility = Visibility.Visible;
                _placeholder.Visibility = Visibility.Collapsed;
            }
            catch (Exception)
            {
                _image.Source = null;
                _image.Visibility = Visibility.Collapsed;
                _placeholder.Text = "!";
                _placeholder.Visibility = Visibility.Visible;
            }
        }
    }
}
