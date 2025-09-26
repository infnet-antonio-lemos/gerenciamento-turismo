using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Services;

namespace gerenciamento_turismo.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly AuthenticationService _authService;

        public LogoutModel(AuthenticationService authService)
        {
            _authService = authService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _authService.SignOutAsync(HttpContext);
            return RedirectToPage("/Index");
        }
    }
}