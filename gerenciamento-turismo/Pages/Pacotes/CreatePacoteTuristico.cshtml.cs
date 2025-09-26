using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Models;
using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Pages.Pacotes
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        [BindProperty]
        public PacoteInput Input { get; set; } = new PacoteInput();

        public bool CadastroRealizado { get; set; } = false;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                // Simular cadastro do pacote
                CadastroRealizado = true;
                return Page();
            }

            return Page();
        }

        public class PacoteInput
        {
            [Required(ErrorMessage = "O título é obrigatório")]
            [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres")]
            [Display(Name = "Título do Pacote")]
            public string Titulo { get; set; } = string.Empty;

            [Required(ErrorMessage = "O preço é obrigatório")]
            [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
            [Display(Name = "Preço (R$)")]
            public decimal Preco { get; set; }

            [Required(ErrorMessage = "A data de início é obrigatória")]
            [Display(Name = "Data de Início")]
            [DataType(DataType.Date)]
            public DateTime DataInicio { get; set; } = DateTime.Now.AddDays(1);

            [Required(ErrorMessage = "A capacidade máxima é obrigatória")]
            [Range(1, int.MaxValue, ErrorMessage = "A capacidade deve ser maior que zero")]
            [Display(Name = "Capacidade Máxima")]
            public int CapacidadeMaxima { get; set; }

            [Display(Name = "Descrição")]
            public string? Descricao { get; set; }
        }
    }
}