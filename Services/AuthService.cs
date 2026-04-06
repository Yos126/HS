using HS.Models;

namespace HS.Services;

public class AuthService : IAuthService
{
    private readonly IDataService _dataService;
    private AppUser? _currentUser;

    public AuthService(IDataService dataService)
    {
        _dataService = dataService;
    }

    public bool IsLoggedIn => _currentUser != null;
    public string? CurrentUserId => _currentUser?.Id;
    public string? CurrentUserEmail => _currentUser?.Email;

    public bool TryGetUserId(out string? userId)
    {
        userId = _currentUser?.Id;
        return _currentUser != null;
    }

    public async Task<(bool success, string? error)> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter email and password");

        await DatabaseService.EnsureInitializedAsync();
        var users = await DatabaseService.Connection.Table<AppUser>().ToListAsync();
        var user = users.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == password);

        if (user == null)
            return (false, "Invalid email or password");

        _currentUser = user;
        return (true, null);
    }

    public async Task<(bool success, string? error)> RegisterAsync(string email, string password, string nickname)
    {
        await DatabaseService.EnsureInitializedAsync();
        var users = await DatabaseService.Connection.Table<AppUser>().ToListAsync();
        if (users.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            return (false, "This email is already in use");

        var user = new AppUser
        {
            Email = email,
            PasswordHash = password,
            CreatedAt = DateTime.UtcNow
        };
        await DatabaseService.Connection.InsertAsync(user);

        var profile = new UserProfile { UserId = user.Id, Nickname = nickname?.Trim() ?? "" };
        await _dataService.SaveProfileAsync(profile);

        _currentUser = user;
        return (true, null);
    }

    public void Logout()
    {
        _currentUser = null;
    }
}
