using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AutoService.Client.ViewModels;
using AutoService.Client.Views;

namespace AutoService.Client;

public partial class App : Application
{
    public static AppServices Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Services = new AppServices();
            ShowLoginWindow(desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ShowLoginWindow(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var loginViewModel = new LoginWindowViewModel(Services.AuthService);
        var loginWindow = new LoginWindow
        {
            DataContext = loginViewModel
        };

        loginViewModel.LoginSucceeded += (_, userName) =>
        {
            var mainViewModel = new MainWindowViewModel(Services, userName);
            mainViewModel.ExitRequested += (_, _) => desktop.Shutdown();

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            desktop.MainWindow = mainWindow;
            mainWindow.Show();
            loginWindow.Close();
        };

        desktop.MainWindow = loginWindow;
    }
}
