namespace Haytrix;

using System.IO;
using System.Runtime.InteropServices;

using Microsoft.Web.WebView2.Core;

public partial class ScreenSaverForm : Form
{
    // Window of the settings dialog to draw the preview in, or zero when running full screen.
    private readonly IntPtr previewParent;

    private bool IsPreview => previewParent != IntPtr.Zero;

    public ScreenSaverForm(IntPtr previewParent = default)
    {
        this.previewParent = previewParent;

        InitializeComponent();

        FormBorderStyle = FormBorderStyle.None;     // No border/title bar

        if (IsPreview)
        {
            TopLevel = false;                       // A child window, see CreateParams
            AutoScaleMode = AutoScaleMode.None;
            Enabled = false;                        // The preview takes no input or focus
            GetClientRect(previewParent, out var rect);
            StartPosition = FormStartPosition.Manual;
            Bounds = new Rectangle(0, 0, rect.Right, rect.Bottom);

            // Exit when the settings dialog is closed or another screensaver is selected.
            var parentCheck = new System.Windows.Forms.Timer { Interval = 250 };
            parentCheck.Tick += (_, _) => { if (!IsWindow(previewParent)) Environment.Exit(0); };
            parentCheck.Start();
        }
        else
        {
            WindowState = FormWindowState.Maximized;    // Maximized (covers taskbar on most setups)
            TopMost = true;                             // Stay on top

            // For true kiosk (cover taskbar completely)
            Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 800, 600);
        }

        // Initialize WebView2

        webView21.Dock = DockStyle.Fill; // Fill the form
        webView21.DefaultBackgroundColor = Color.Black; // No white flash while loading

        InitializeWebViewAsync();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            if (IsPreview)
            {
                cp.Parent = previewParent;
            }
            return cp;
        }
    }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    private async void InitializeWebViewAsync()
    {
        var userDataFolder = Path.Combine(Path.GetTempPath(), "HaytrixWebView2");
        var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
        await webView21.EnsureCoreWebView2Async(env);

        // Capture keyboard events from WebView2 to exit on any key
        webView21.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
        webView21.CoreWebView2.Settings.IsScriptEnabled = true;

        // Inject script to exit on any keyboard or (significant) mouse activity.
        // The preview must not react to the mouse moving over it.
        if (!IsPreview) await webView21.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
                (function () {
                    var origin = null;
                    function exit() { window.chrome.webview.postMessage('exit'); }
                    document.addEventListener('keydown', exit, true);
                    document.addEventListener('mousedown', exit, true);
                    document.addEventListener('wheel', exit, true);
                    document.addEventListener('mousemove', function (e) {
                        if (origin === null) { origin = { x: e.screenX, y: e.screenY }; return; }
                        if (Math.abs(e.screenX - origin.x) > 10 || Math.abs(e.screenY - origin.y) > 10) {
                            exit();
                        }
                    }, true);
                })();
            ");

        // Listen for messages from WebView2
        webView21.CoreWebView2.WebMessageReceived += (sender, args) =>
        {
            if (args.TryGetWebMessageAsString() == "exit")
            {
                Application.Exit();
            }
        };

        // Read HTML from embedded resource
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        var resourceName = "Haytrix.assets.matrix.html";

        using var stream = assembly.GetManifestResourceStream(resourceName);

        if (stream != null)
        {
            using var reader = new StreamReader(stream);
            var htmlContent = await reader.ReadToEndAsync();
            webView21.NavigateToString(htmlContent);
        }

        // Optional: Handle full-screen video in page
        webView21.CoreWebView2.ContainsFullScreenElementChanged += (sender, args) =>
        {
            // Already full screen, but you can add extra logic if needed
        };
    }
}