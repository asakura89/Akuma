using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Akuma;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using NPOI.HSSF.UserModel;

// Drives the real app: start and stop a task, check the grid, export, hide and show, save a picture.
static class Program
{
    static Int32 failed;

    [STAThread]
    static Int32 Main(String[] args)
    {
        foreach (String old in Directory.GetFiles(".", "Exported_Akuma_*"))
            File.Delete(old);

        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            // Wine stalls with the default GPU drawing; ignored on Linux
            .With(new Win32PlatformOptions { RenderingMode = [Win32RenderingMode.Software], CompositionMode = [Win32CompositionMode.RedirectionSurface] })
            .AfterSetup(builder => Dispatcher.UIThread.Post(Start, DispatcherPriority.Background))
            .StartWithClassicDesktopLifetime(args);
    }

    static async void Start()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: MainFormUX form } desktop)
            return;

        try { await Run(form); }
        catch (Exception ex) { failed++; Console.WriteLine(ex); }
        desktop.Shutdown(failed);
    }

    static async Task Run(MainFormUX form)
    {
        await Task.Delay(500);
        Console.WriteLine("runtime " + Environment.Version + ", window " + form.TryGetPlatformHandle()?.HandleDescriptor);
        var grid = form.GetVisualDescendants().OfType<TableView>().Single();
        var input = form.GetVisualDescendants().OfType<TextBox>().Single(t => t.PlaceholderText == "What you are doing ?");

        Click(form, "Start");
        Check("start without a task name shows the hint", (await CloseDialog(form)).Contains("You forgot"));

        Int32 before = grid.ItemCount;
        input.Text = "port akuma";
        Click(form, "Start");
        await Task.Delay(1200);
        Click(form, "Stop");
        Check("stop adds one row", grid.ItemCount == before + 1);

        Click(form, "Expand");
        await Task.Delay(500);
        // Windows rounds the width by a pixel
        Check("expand", Math.Abs(form.Width - 613) < 2);
        Save(form, "main.png");

        Menu(form, "Export", "Excel");
        Check("excel export says done", (await CloseDialog(form)).StartsWith("Done."));
        using (FileStream stream = File.OpenRead(Directory.GetFiles(".", "*.xls").Single()))
        {
            var sheet = new HSSFWorkbook(stream).GetSheetAt(0);
            Check("excel has every task, also the first", sheet.LastRowNum == grid.ItemCount && sheet.GetRow(1).GetCell(2).StringCellValue == "port akuma");
        }

        Menu(form, "Export", "Text");
        await CloseDialog(form);
        Check("todo.txt has every task", File.ReadAllLines(Directory.GetFiles(".", "*.txt").Single()).Length == grid.ItemCount);

        Click(form, "Collapse");
        await Task.Delay(300);
        Check("collapse", Math.Abs(form.Width - 169) < 2);

        Menu(form, "Hide");
        await Task.Delay(200);
        Boolean hidden = !form.IsVisible;
        form.ShowFromTray();
        await Task.Delay(200);
        Check("hide, then show from tray", hidden && form.IsVisible);
    }

    static void Click(MainFormUX form, String text)
    {
        form.GetVisualDescendants().OfType<Button>().Single(b => text.Equals(b.Content)).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    static void Menu(MainFormUX form, params String[] path)
    {
        ItemsControl item = form.ContextMenu;
        foreach (String header in path)
            item = item.ItemsSource.Cast<MenuItem>().Single(m => header.Equals(m.Header));
        item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    }

    static async Task<String> CloseDialog(MainFormUX form)
    {
        await Task.Delay(400);
        Window dialog = form.OwnedWindows.Single();
        String message = dialog.GetVisualDescendants().OfType<TextBlock>().First(t => !(t.GetVisualParent() is Avalonia.Controls.Presenters.ContentPresenter)).Text;
        dialog.Close();
        await Task.Delay(100);
        return message;
    }

    static void Check(String name, Boolean ok)
    {
        if (!ok) failed++;
        Console.WriteLine((ok ? "ok   " : "BAD  ") + name);
    }

    static void Save(Window window, String file)
    {
        var bitmap = new RenderTargetBitmap(new PixelSize((Int32)window.Bounds.Width, (Int32)window.Bounds.Height));
        bitmap.Render(window);
        bitmap.Save(file, new PngBitmapEncoderOptions());
    }
}
