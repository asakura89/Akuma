using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Akuma;

// Drives the real main form: start a task, stop it, expand, check the grid, save a picture.
static class Program
{
    [STAThread]
    static Int32 Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Console.WriteLine("runtime " + Environment.Version);

        var form = new MainFormUX();
        var grid = form.Controls.OfType<DataGridView>().Single();
        Int32 before = -1, after = -1, step = 0;
        var timer = new Timer { Interval = 1200 };
        timer.Tick += (sender, args) =>
        {
            switch (++step)
            {
                case 1:
                    before = grid.Rows.Count;
                    form.Controls["txtTask"].Text = "port akuma";
                    Click(form, "lnkStart");
                    break;
                case 2:
                    Click(form, "lnkStart");
                    Click(form, "lnkExpand");
                    break;
                default:
                    timer.Stop();
                    after = grid.Rows.Count;
                    using (var bitmap = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
                        bitmap.Save("main.png");
                    }
                    form.Close();
                    break;
            }
        };
        timer.Start();
        Application.Run(form);

        Console.WriteLine("rows " + before + " -> " + after);
        return after == before + 1 ? 0 : 1;
    }

    static void Click(MainFormUX form, String link)
    {
        typeof(MainFormUX).GetMethod(link + "_LinkClicked", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(form, new Object[] { null, null });
    }
}
