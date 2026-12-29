using System;
using System.Windows;
using System.Windows.Threading;

namespace WorldClockWidget;

public partial class App : Application
{
    // A WinExe app shows nothing in a launching terminal even when it crashes -
    // without this, an unhandled exception just looks like the app silently
    // failed to open. These show the real error instead, wherever it happens.
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            ShowCrashDialog(e.Exception);
            e.Handled = true;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            ShowCrashDialog(e.ExceptionObject as Exception);
        };
    }

    private static void ShowCrashDialog(Exception exception)
    {
        MessageBox.Show(
            exception?.ToString() ?? "An unknown error occurred.",
            "World Clock Widget - Unexpected Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
}
