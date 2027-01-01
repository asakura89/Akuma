using System;
using Avalonia;

namespace Akuma
{
    static class Program
    {
        [STAThread]
        static void Main(String[] args)
        {
            AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
        }
    }
}
