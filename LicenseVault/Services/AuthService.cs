using LicenseVault.Data.Repositories;
using LicenseVault.Models;

namespace LicenseVault.Services;

public class AuthService
{
    private readonly IUserRepository _userRepo;

    public User? CurrentUser { get; private set; }
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<bool> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        var user = await _userRepo.GetByUsernameAsync(username.Trim());
        if (user == null) return false;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return false;

        CurrentUser = user;
        return true;
    }

    public void Logout() => CurrentUser = null;
}
