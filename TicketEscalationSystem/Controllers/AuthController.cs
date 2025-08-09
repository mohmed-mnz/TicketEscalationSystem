using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TicketEscalationSystem.Controllers
{
    public class AuthController : Controller
    {
        private static readonly List<(string Username, string Password, string Role)> FakeUsers = new()
        {
            ("support", "123", "Support"),
            ("operations", "123", "Operations"),
            ("admin", "123", "Admin")
        };

        [HttpPost("/api/login")]
        public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
        {
            var user = FakeUsers.FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user == default)
            {
                return Redirect("/");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return Redirect("/displaytickets");
        }

        [HttpPost("/api/logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");

        }
    }
}