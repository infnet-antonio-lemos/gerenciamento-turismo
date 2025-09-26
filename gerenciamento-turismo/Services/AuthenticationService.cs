using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using gerenciamento_turismo.Services;

namespace gerenciamento_turismo.Services
{
    public class AuthenticationService
    {
        private readonly string _username = "admin";
        private readonly string _password = "123456";

        public bool ValidateUser(string username, string password)
        {
            var isValid = username == _username && password == _password;
            
            if (isValid)
            {
                LoggingService.LogUserLogin(username);
            }
            else
            {
                LoggingService.Log($"Tentativa de login falhada para usuário: {username}");
            }
            
            return isValid;
        }

        public ClaimsPrincipal CreateClaimsPrincipal(string username)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.NameIdentifier, username)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        public async Task SignInAsync(HttpContext httpContext, string username)
        {
            var principal = CreateClaimsPrincipal(username);
            
            var properties = new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
            };

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
            LoggingService.Log($"Usuário {username} autenticado com sucesso");
        }

        public async Task SignOutAsync(HttpContext httpContext)
        {
            var username = httpContext.User?.Identity?.Name ?? "Desconhecido";
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            LoggingService.LogUserLogout(username);
        }
    }
}