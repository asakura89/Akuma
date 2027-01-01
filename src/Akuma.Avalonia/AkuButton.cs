using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Akuma
{
    public class AkuButton : Button
    {
        // without this the theme finds no template for AkuButton and draws nothing
        protected override Type StyleKeyOverride => typeof(Button);

        public AkuButton(String text)
        {
            Content = text;
            Height = 40;
            CornerRadius = new CornerRadius(0);
            BorderThickness = new Thickness(1);
            BorderBrush = Brushes.Black;
            Background = new SolidColorBrush(AkuColor.DefaultBeginColor);
            Foreground = Brushes.White;
            HorizontalAlignment = HorizontalAlignment.Stretch;
            HorizontalContentAlignment = HorizontalAlignment.Center;
            VerticalContentAlignment = VerticalAlignment.Center;

            // the theme repaints hovered and pressed buttons with these
            Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(AkuColor.DefaultEndColor);
            Resources["ButtonBackgroundPressed"] = new SolidColorBrush(AkuColor.DefaultEndColor);
            Resources["ButtonForegroundPointerOver"] = Brushes.White;
            Resources["ButtonForegroundPressed"] = Brushes.White;
        }
    }
}
