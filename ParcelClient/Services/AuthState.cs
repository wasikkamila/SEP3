using ParcelClient.Model;

namespace ParcelClient.Services;

public class AuthState
{
    private static readonly Dictionary<string, (string Password, UserRole Role)> Users = new()
    {
        ["worker"] = ("worker", UserRole.Worker),
        ["admin"]  = ("admin",  UserRole.Admin)
    };

    public string? Username { get; private set; }
    public UserRole? Role { get; private set; }
    public bool IsLoggedIn => Role != null;

    public bool Login(string username, string password)
    {
        if (Users.TryGetValue(username.Trim().ToLower(), out var user) && user.Password == password)
        {
            Username = username.Trim().ToLower();
            Role = user.Role;
            return true;
        }
        return false;
    }

    public void Logout()
    {
        Username = null;
        Role = null;
    }
}