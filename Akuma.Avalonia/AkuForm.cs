using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Akuma
{
    public class AkuForm : Window
    {
        protected override Type StyleKeyOverride => typeof(Window);

        public AkuForm() : this(AkuColor.DefaultBeginColor, AkuColor.DefaultEndColor) { }

        public AkuForm(Color beginColor, Color endColor)
        {
            WindowDecorations = WindowDecorations.None;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            RequestedThemeVariant = ThemeVariant.Light;
            FontFamily = new FontFamily("Trebuchet MS, Inter, sans-serif");
            FontSize = 13;
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(beginColor, 0), new GradientStop(endColor, 1) }
            };

            // the theme's input boxes are see-through, which looks grey on the dark background
            foreach (String box in new[] { "TextControlBackground", "ComboBoxBackground" })
                foreach (String state in new[] { "", "PointerOver", "Focused" })
                    Resources[box + state] = Brushes.White;

            // replaces the user32 ReleaseCapture/SendMessage drag
            PointerPressed += (sender, args) =>
            {
                if (args.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                    BeginMoveDrag(args);
            };
        }
    }
}
