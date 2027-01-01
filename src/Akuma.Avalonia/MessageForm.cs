using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Akuma
{
    // what Alert, Confirm and Prompt share: a message, an optional input, a row of buttons
    public abstract class MessageForm : AkuForm
    {
        protected MessageForm(String title, String message, Control input, params AkuButton[] buttons)
            : base(AkuColor.DialogBeginColor, AkuColor.DialogEndColor)
        {
            Title = title;
            Width = 240;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var body = new StackPanel { Margin = new Thickness(10, 20), Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
            body.Children.Add(new TextBlock
            {
                Text = message,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
            if (input != null)
                body.Children.Add(input);

            var row = new Grid();
            foreach (AkuButton button in buttons)
            {
                Grid.SetColumn(button, row.ColumnDefinitions.Count);
                row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                row.Children.Add(button);
            }

            DockPanel.SetDock(row, Dock.Bottom);
            // here, not on the window: SizeToContent ignores the window's MinHeight
            Content = new DockPanel { MinHeight = 140, Children = { row, body } };
        }

        protected static AkuButton CreateButton(String text, Boolean isDefault, Boolean isCancel)
        {
            return new AkuButton(text) { IsDefault = isDefault, IsCancel = isCancel };
        }
    }
}
