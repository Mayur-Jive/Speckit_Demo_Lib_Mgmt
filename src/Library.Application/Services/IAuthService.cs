namespace Library.Application.Services;

public interface IAuthService
{
    Task<string> RegisterAsync(string userName, string password, string role, CancellationToken cancellationToken = default);
    Task<string> LoginAsync(string userName, string password, CancellationToken cancellationToken = default);
}