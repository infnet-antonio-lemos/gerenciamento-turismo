using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public class PacoteTuristico : ISoftDelete
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "O título deve ter entre 5 e 200 caracteres")]
        [Display(Name = "Título do Pacote")]
        public string Titulo { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "A data de início é obrigatória")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Início")]
        public DateTime DataInicio { get; set; }
        
        [Required(ErrorMessage = "A capacidade máxima é obrigatória")]
        [Range(1, 100, ErrorMessage = "A capacidade máxima deve estar entre 1 e 100 pessoas")]
        [Display(Name = "Capacidade Máxima")]
        public int CapacidadeMaxima { get; set; }
        
        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, 99999.99, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 99.999,99")]
        [DataType(DataType.Currency)]
        [Display(Name = "Preço (R$)")]
        public decimal Preco { get; set; }
        
        public List<Destino> Destinos { get; set; } = new List<Destino>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public DateTime? DeletedAt { get; set; }
    }
}