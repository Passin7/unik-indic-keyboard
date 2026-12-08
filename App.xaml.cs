using System.Windows;

namespace UnikIndicKeyboard;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Global exception handler
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            MessageBox.Show($"Fatal error: {args.ExceptionObject}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Environment.Exit(1);
        };
        
        DispatcherUnhandledException += (sender, args) =>
        {
            MessageBox.Show($"Error: {args.Exception.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            args.Handled = true;
        };
    }
}