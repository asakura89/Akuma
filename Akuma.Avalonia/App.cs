using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Themes.Fluent;

namespace Akuma
{
    public class App : Application
    {
        public override void Initialize()
        {
            Name = "Akuma";
            Styles.Add(new FluentTheme());
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var form = new MainFormUX();
                desktop.MainWindow = form;
                TrayIcon.SetIcons(this, new TrayIcons { CreateTrayIcon(form) });
            }

            base.OnFrameworkInitializationCompleted();
        }

        private static TrayIcon CreateTrayIcon(MainFormUX form)
        {
            var show = new NativeMenuItem("Show");
            show.Click += (sender, args) => form.ShowFromTray();
            var exit = new NativeMenuItem("Exit");
            exit.Click += (sender, args) => form.ConfirmExit();

            var tray = new TrayIcon
            {
                Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://Akuma.Avalonia/schedule.ico"))),
                ToolTipText = "Akuma",
                Menu = new NativeMenu { Items = { show, exit } }
            };
            // one click, not two: Avalonia has no tray double-click
            tray.Clicked += (sender, args) =>
            {
                if (form.IsVisible)
                    form.Hide();
                else
                    form.ShowFromTray();
            };

            return tray;
        }
    }
}
