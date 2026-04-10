namespace AutoService.Client.Services;

public interface IAuthService
{
    bool TryLogin(string login, string password, out string errorMessage);
    bool Register(string login, string password, out string errorMessage);
}
