using System;
using System.Drawing;
using System.Windows.Forms;
using Aku;

// Shows each dialog, saves a picture of it, closes it. Also compiles with Mono's mcs, so keep the C# old.
static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Console.WriteLine("runtime " + Environment.Version);

        Capture(new Alert("This is Alert!"), "alert.png");
        Capture(new Confirm("You sure want to Confirm this?"), "confirm.png");
        Capture(new Prompt("What's your favorite color?"), "prompt.png");

        try
        {
            AkuForm.ReleaseCapture();
            Console.WriteLine("user32 drag call: OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine("user32 drag call: FAIL " + ex.GetType().Name);
        }
    }

    static void Capture(Form form, String file)
    {
        var timer = new Timer { Interval = 800 };
        timer.Tick += (sender, args) =>
        {
            timer.Stop();
            using (var bitmap = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
                bitmap.Save(file);
            }
            Console.WriteLine("shown " + form.Text + " " + form.Size);
            form.Close();
        };
        timer.Start();
        Application.Run(form);
    }
}
