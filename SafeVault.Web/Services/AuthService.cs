
using SafeVault.Web.Data;
using SafeVault.Web.Models;
using BCrypt.Net;

namespace SafeVault.Web.Services;
public class AuthService
{
    private readonly AppDbContext _db;
    public AuthService(AppDbContext db) { _db = db; }

    public User? Authenticate(string username, string password)
    {
        var user = _db.Users.SingleOrDefault(u => u.Username == username);
        if (user == null) return null;
        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }

    public static string Sanitize(string input)
    {
        return System.Net.WebUtility.HtmlEncode(input.Trim());
    }
}
