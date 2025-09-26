using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Models;

namespace gerenciamento_turismo.Pages.Viagens
{
    public class CreateViagemCompletaModel : PageModel
    {
        [BindProperty]
        public ViagemCompleta ViagemCompleta { get; set; } = new ViagemCompleta();

        public bool CadastroRealizado { get; set; } = false;
        public string MensagemSucesso { get; set; } = string.Empty;

        public void OnGet()
        {
            ViagemCompleta.DataInicio = DateTime.Now.AddDays(7);
            ViagemCompleta.DataFim = DateTime.Now.AddDays(14);
        }

        public IActionResult OnPost()
        {
            if (ViagemCompleta.DataFim <= ViagemCompleta.DataInicio)
            {
                ModelState.AddModelError("ViagemCompleta.DataFim", 
                    "A data de fim deve ser posterior à data de início");
            }

            if (ViagemCompleta.DataInicio < DateTime.Now.Date)
            {
                ModelState.AddModelError("ViagemCompleta.DataInicio", 
                    "A data de início não pode ser no passado");
            }

            if (ModelState.IsValid)
            {
                CadastroRealizado = true;
                
                int totalDias = (ViagemCompleta.DataFim - ViagemCompleta.DataInicio).Days;
                
                MensagemSucesso = $"Viagem de {totalDias} dias para {ViagemCompleta.CidadeDestino}, " +
                                 $"{ViagemCompleta.PaisDestino} cadastrada com sucesso!";

                return Page();
            }

            return Page();
        }
    }
}