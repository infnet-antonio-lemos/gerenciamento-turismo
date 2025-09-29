using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public class Destino : ISoftDelete
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A cidade é obrigatória")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "A cidade deve ter entre 2 e 100 caracteres")]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "O país é obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O país deve ter entre 2 e 100 caracteres")]
        public string Pais { get; set; } = string.Empty;

        public DateTime? DeletedAt { get; set; }
    }
}