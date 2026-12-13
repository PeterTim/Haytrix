namespace Haytrix;

internal static class Program
{
    /// <summary>
    ///  Windows starts a screensaver with one of these arguments:
    ///  /s - run full screen, /c[:hwnd] - show settings, /p hwnd - draw the small preview.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var mode = args.Length > 0 ? args[0].ToLowerInvariant() : "/s";

        if (mode.StartsWith("/p"))
        {
            // The handle comes as "/p 1234" or "/p:1234".
            var handle = mode.Length > 3 ? mode[3..] : args.ElementAtOrDefault(1);
            if (long.TryParse(handle, out var hwnd) && hwnd != 0)
            {
                Application.Run(new ScreenSaverForm((IntPtr)hwnd));
            }
            return;
        }

        if (mode.StartsWith("/c"))
        {
            MessageBox.Show("Haytrix has no settings.", "Haytrix", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Application.Run(new ScreenSaverForm());
    }
}
