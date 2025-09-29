using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public class Cliente : ISoftDelete
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
        public string Nome { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(150, ErrorMessage = "O email não pode exceder 150 caracteres")]
        public string Email { get; set; } = string.Empty;
        
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public DateTime? DeletedAt { get; set; }
    }
}