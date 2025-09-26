using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public class ViagemCompleta
    {
        [Required(ErrorMessage = "O nome do cliente é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        [Display(Name = "Nome Completo do Cliente")]
        public string NomeCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(150, ErrorMessage = "Email muito longo")]
        [Display(Name = "Email do Cliente")]
        public string EmailCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Telefone deve ter entre 10 e 15 caracteres")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "O título do pacote é obrigatório")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "O título deve ter entre 5 e 200 caracteres")]
        [Display(Name = "Título do Pacote Turístico")]
        public string TituloPacote { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição do pacote é obrigatória")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 1000 caracteres")]
        [Display(Name = "Descrição do Pacote")]
        public string DescricaoPacote { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(1.00, 50000.00, ErrorMessage = "O preço deve estar entre R$ 1,00 e R$ 50.000,00")]
        [Display(Name = "Preço Total (R$)")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "A cidade de destino é obrigatória")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "A cidade deve ter entre 2 e 100 caracteres")]
        [Display(Name = "Cidade de Destino")]
        public string CidadeDestino { get; set; } = string.Empty;

        [Required(ErrorMessage = "O país de destino é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O país deve ter entre 2 e 100 caracteres")]
        [Display(Name = "País de Destino")]
        public string PaisDestino { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de início é obrigatória")]
        [Display(Name = "Data de Início da Viagem")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "A data de fim é obrigatória")]
        [Display(Name = "Data de Fim da Viagem")]
        [DataType(DataType.Date)]
        public DateTime DataFim { get; set; } = DateTime.Now.AddDays(14);

        [Required(ErrorMessage = "O número de pessoas é obrigatório")]
        [Range(1, 50, ErrorMessage = "O número de pessoas deve estar entre 1 e 50")]
        [Display(Name = "Número de Pessoas")]
        public int NumeroPessoas { get; set; } = 1;

        [Display(Name = "Observações")]
        [StringLength(500, ErrorMessage = "Observações não podem exceder 500 caracteres")]
        public string? Observacoes { get; set; }

        [Required(ErrorMessage = "É obrigatório aceitar os termos")]
        [Display(Name = "Aceito os termos e condições")]
        public bool AceitoTermos { get; set; }
    }
}