using System;
using System.Linq;
using System.Threading.Tasks;
using Aku;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;

// Opens each dialog, presses its buttons, checks the answer, saves a picture.
class App : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            return;

        var owner = new AkuForm { Width = 180, Height = 262, Title = "AkuForm" };
        desktop.MainWindow = owner;
        Dispatcher.UIThread.Post(async () =>
        {
            Int32 exitCode = 1;
            try { exitCode = await Run(owner); }
            catch (Exception ex) { Console.WriteLine(ex); }
            desktop.Shutdown(exitCode);
        }, DispatcherPriority.Background);
        base.OnFrameworkInitializationCompleted();
    }

    static async Task<Int32> Run(Window owner)
    {
        Console.WriteLine("runtime " + Environment.Version + ", window " + owner.TryGetPlatformHandle()?.HandleDescriptor);
        await Task.Delay(500);
        Save(owner, "form.png");

        Boolean ok = true;
        ok &= await Check<Object>(owner, new Alert("This is Alert!"), "Ok", null);
        ok &= await Check(owner, new Confirm("You sure want to Confirm this?"), "Ok", true);
        ok &= await Check(owner, new Confirm("You sure want to Confirm this?"), "Cancel", false);
        ok &= await Check(owner, new Prompt("What's your favorite color?"), "Ok", "teal");
        ok &= await Check<String>(owner, new Prompt("What's your favorite color?"), "Cancel", null);
        return ok ? 0 : 1;
    }

    static async Task<Boolean> Check<T>(Window owner, Window dialog, String button, T expected)
    {
        Task<T> answer = dialog.ShowDialog<T>(owner);
        await Task.Delay(400);
        TextBox input = dialog.GetVisualDescendants().OfType<TextBox>().FirstOrDefault();
        if (input != null)
            input.Text = "teal";
        await Task.Delay(100);
        if (button == "Ok")
            Save(dialog, dialog.Title.ToLowerInvariant() + ".png");
        dialog.GetVisualDescendants().OfType<AkuButton>().Single(b => button.Equals(b.Content))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        T actual = await answer;
        Boolean same = Equals(actual, expected);
        Console.WriteLine((same ? "ok   " : "BAD  ") + dialog.Title + " " + button + " -> " + (actual?.ToString() ?? "null"));
        return same;
    }

    static void Save(Window window, String file)
    {
        var bitmap = new RenderTargetBitmap(new PixelSize((Int32)window.Bounds.Width, (Int32)window.Bounds.Height));
        bitmap.Render(window);
        bitmap.Save(file, new PngBitmapEncoderOptions());
    }
}

static class Program
{
    [STAThread]
    static Int32 Main(String[] args)
    {
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            // Wine stalls with the default GPU drawing; ignored on Linux
            .With(new Win32PlatformOptions { RenderingMode = [Win32RenderingMode.Software], CompositionMode = [Win32CompositionMode.RedirectionSurface] })
            .StartWithClassicDesktopLifetime(args);
    }
}
