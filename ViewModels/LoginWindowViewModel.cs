using AutoService.Client.Services;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.Client.ViewModels;

public sealed class LoginWindowViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _statusMessage = string.Empty;
    private IBrush _statusBrush = Brushes.DarkSlateBlue;

    public LoginWindowViewModel(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new RelayCommand(Authorize);
        RegisterCommand = new RelayCommand(Register);
    }

    public event EventHandler<string>? LoginSucceeded;

    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(HasStatusMessage));
            }
        }
    }

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public IBrush StatusBrush
    {
        get => _statusBrush;
        set => SetProperty(ref _statusBrush, value);
    }

    public IRelayCommand LoginCommand { get; }
    public IRelayCommand RegisterCommand { get; }

    private void Authorize()
    {
        if (_authService.TryLogin(Login, Password, out var error))
        {
            StatusMessage = "Авторизация успешна.";
            StatusBrush = Brushes.SeaGreen;
            LoginSucceeded?.Invoke(this, Login.Trim());
            return;
        }

        StatusMessage = error;
        StatusBrush = Brushes.IndianRed;
    }

    private void Register()
    {
        if (_authService.Register(Login, Password, out var error))
        {
            StatusMessage = "Регистрация выполнена. Теперь можно войти под созданным пользователем.";
            StatusBrush = Brushes.SeaGreen;
            return;
        }

        StatusMessage = error;
        StatusBrush = Brushes.IndianRed;
    }
}
