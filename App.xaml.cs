using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MyWpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Intercepts silent crashes and shows the exact exception details
            this.DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show(
                    $"Error Details:\n\n{args.Exception.Message}\n\nStack Trace:\n{args.Exception.StackTrace}",
                    "Application Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                );

                // Prevents the application from closing automatically
                args.Handled = true; 
            };
        }
    }
}