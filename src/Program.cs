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
            // No preview: without this the settings dialog would launch the full screen version.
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
