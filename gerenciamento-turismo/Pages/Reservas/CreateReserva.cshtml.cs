using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Models;
using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Pages.Reservas
{
    public class CreateReservaModel : PageModel
    {
        [BindProperty]
        public ReservaInput Input { get; set; } = new ReservaInput();

        public bool CadastroRealizado { get; set; } = false;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                // Simular cadastro da reserva
                CadastroRealizado = true;
                return Page();
            }

            return Page();
        }

        public class ReservaInput
        {
            [Required(ErrorMessage = "O nome do cliente é obrigatório")]
            [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres")]
            [Display(Name = "Nome do Cliente")]
            public string NomeCliente { get; set; } = string.Empty;

            [Required(ErrorMessage = "O email é obrigatório")]
            [EmailAddress(ErrorMessage = "Email inválido")]
            [Display(Name = "Email do Cliente")]
            public string EmailCliente { get; set; } = string.Empty;

            [Required(ErrorMessage = "O título do pacote é obrigatório")]
            [Display(Name = "Título do Pacote")]
            public string TituloPacote { get; set; } = string.Empty;

            [Required(ErrorMessage = "A data da reserva é obrigatória")]
            [Display(Name = "Data da Reserva")]
            [DataType(DataType.Date)]
            public DateTime DataReserva { get; set; } = DateTime.Now;
        }
    }
}