using DataModels.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using ServicesLayer.Interfaces;
using System.Security.Claims;

namespace ServicesLayer.Services;

public class AuthService(IHttpContextAccessor _httpContextAccessor, IAuthenticationService _authenticationService) : IAuthService
{
    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = FakeUsers.FirstOrDefault(x => x.Username == username && x.Password == password);
        if (user is null)
            return false;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
        };

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await _authenticationService.SignInAsync(_httpContextAccessor.HttpContext!, "Cookies", principal, null);

        return true;
    }


    public async Task LogoutAsync()
    {
        await _authenticationService.SignOutAsync(_httpContextAccessor.HttpContext!, "Cookies", null);
    }

    private static readonly List<AppUser> FakeUsers = new()
    {
        new AppUser { Username = "support", Password = "123", Role = "Support" },
        new AppUser { Username = "operations", Password = "123", Role = "Operations" },
        new AppUser { Username = "admin", Password = "123", Role = "Admin" }
    };
}
