using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public class ViagemCompleta
    {
        // Dados do Cliente
        [Required(ErrorMessage = "O nome do cliente é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
        [Display(Name = "Nome Completo do Cliente")]
        public string NomeCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(150, ErrorMessage = "O email não pode exceder 150 caracteres")]
        [Display(Name = "Email do Cliente")]
        public string EmailCliente { get; set; } = string.Empty;

        // Dados do Pacote
        [Required(ErrorMessage = "O título do pacote é obrigatório")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "O título deve ter entre 5 e 200 caracteres")]
        [Display(Name = "Título do Pacote Turístico")]
        public string TituloPacote { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(1.00, 50000.00, ErrorMessage = "O preço deve estar entre R$ 1,00 e R$ 50.000,00")]
        [Display(Name = "Preço Total (R$)")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "A data de início é obrigatória")]
        [Display(Name = "Data de Início da Viagem")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "A capacidade máxima é obrigatória")]
        [Range(1, 100, ErrorMessage = "A capacidade deve estar entre 1 e 100 pessoas")]
        [Display(Name = "Capacidade Máxima")]
        public int CapacidadeMaxima { get; set; } = 10;

        // Dados do Destino
        [Required(ErrorMessage = "A cidade de destino é obrigatória")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "A cidade deve ter entre 2 e 100 caracteres")]
        [Display(Name = "Cidade de Destino")]
        public string CidadeDestino { get; set; } = string.Empty;

        [Required(ErrorMessage = "O país de destino é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O país deve ter entre 2 e 100 caracteres")]
        [Display(Name = "País de Destino")]
        public string PaisDestino { get; set; } = string.Empty;
    }
}