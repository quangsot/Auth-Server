using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AuthServer.API
{
    public static class Setup
    {
        public const string ScalarWindowTitle = "AuthServer API Reference";

        public static void OpenScalarApiReference(WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                return;
            }

            var appUrl = app.Urls.FirstOrDefault(url => url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                ?? app.Urls.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(appUrl))
            {
                return;
            }

            var scalarUrl = $"{appUrl.TrimEnd('/')}/scalar/v1";

            if (TryRefreshOpenScalarWindow(app))
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = scalarUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Could not open Scalar API reference at {ScalarUrl}", scalarUrl);
            }
        }

        private static bool TryRefreshOpenScalarWindow(WebApplication app)
        {
            if (!OperatingSystem.IsWindows())
            {
                return false;
            }

            var browserProcessNames = new[] { "msedge", "chrome", "firefox", "brave", "opera", "vivaldi" };

            foreach (var processName in browserProcessNames)
            {
                foreach (var process in Process.GetProcessesByName(processName))
                {
                    using (process)
                    {
                        if (process.MainWindowHandle == IntPtr.Zero ||
                            !process.MainWindowTitle.Contains(ScalarWindowTitle, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        ShowWindow(process.MainWindowHandle, SW_RESTORE);
                        SetForegroundWindow(process.MainWindowHandle);
                        PressF5();

                        app.Logger.LogInformation("Refreshed existing Scalar API reference window.");
                        return true;
                    }
                }
            }

            return false;
        }

        private static void PressF5()
        {
            keybd_event(VK_F5, 0, 0, UIntPtr.Zero);
            keybd_event(VK_F5, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }

        private const int SW_RESTORE = 9;
        private const byte VK_F5 = 0x74;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    }
}
