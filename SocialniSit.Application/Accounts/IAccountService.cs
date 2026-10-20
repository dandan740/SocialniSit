namespace SocialniSit.Application.Accounts;

public interface IAccountService
{
    Task<AccountResult> RegisterAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<AccountResult> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default);

    Task SignOutAsync();
}
