using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Models;
using gerenciamento_turismo.Services;

namespace gerenciamento_turismo.Pages.Pacotes
{
    public class DescontoModel : PageModel
    {
        [BindProperty]
        public decimal PrecoOriginal { get; set; }

        public decimal PrecoComDesconto { get; set; }
        public bool CalculoRealizado { get; set; } = false;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (PrecoOriginal > 0)
            {
                CalculateDelegate calcularDesconto = DescontoService.AplicarDesconto10;
                PrecoComDesconto = calcularDesconto(PrecoOriginal);
                CalculoRealizado = true;
            }

            return Page();
        }
    }
}