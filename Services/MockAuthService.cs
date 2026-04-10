namespace AutoService.Client.Services;

public sealed class MockAuthService : IAuthService
{
    private readonly Dictionary<string, string> _users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["admin"] = "1234",
        ["manager"] = "1111"
    };

    public bool TryLogin(string login, string password, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Введите логин и пароль.";
            return false;
        }

        if (_users.TryGetValue(login.Trim(), out var savedPassword) && savedPassword == password)
        {
            errorMessage = string.Empty;
            return true;
        }

        errorMessage = "Неверный логин или пароль.";
        return false;
    }

    public bool Register(string login, string password, out string errorMessage)
    {
        login = login.Trim();

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Для регистрации заполните логин и пароль.";
            return false;
        }

        if (password.Length < 4)
        {
            errorMessage = "Пароль должен содержать минимум 4 символа.";
            return false;
        }

        if (_users.ContainsKey(login))
        {
            errorMessage = "Пользователь с таким логином уже существует.";
            return false;
        }

        _users[login] = password;
        errorMessage = string.Empty;
        return true;
    }
}
