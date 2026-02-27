using SecureApi.Models;

namespace SecureApi.Services;

public interface IAuthService
{
    (bool Success, string? UserId, string? Role) ValidateCredentials(string username, string password);
}

/// <summary>
/// Demo auth - in production use Identity, Azure AD, or proper password hashing.
/// </summary>
public class AuthService : IAuthService
{
    private static readonly Dictionary<string, (string PasswordHash, string Role)> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["alice"] = ("alice123", "Admin"),
        ["bob"] = ("bob123", "User"),
    };

    public (bool Success, string? UserId, string? Role) ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return (false, null, null);

        if (Users.TryGetValue(username, out var user) && user.PasswordHash == password)
            return (true, username.ToLowerInvariant(), user.Role);

        return (false, null, null);
    }
}
