using System.ComponentModel.DataAnnotations;

namespace gerenciamento_turismo.Models
{
    public delegate void CapacityReachedEventHandler(object sender, CapacityEventArgs e);

    public class CapacityEventArgs : EventArgs
    {
        public PacoteTuristico PacoteTuristico { get; set; } = new PacoteTuristico();
        public int ReservasAtuais { get; set; }
        public int CapacidadeMaxima { get; set; }
        public string TipoAlerta { get; set; } = string.Empty; // "QUASE_LOTADO" ou "LOTADO"
    }

    public class Reserva : ISoftDelete
    {
        public static event CapacityReachedEventHandler? CapacityReached;

        public int Id { get; set; }

        [Required(ErrorMessage = "Selecione um cliente")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        [Required(ErrorMessage = "Selecione um pacote turístico")]
        [Display(Name = "Pacote Turístico")]
        public int PacoteTuristicoId { get; set; }

        public PacoteTuristico? PacoteTuristico { get; set; }

        [Required(ErrorMessage = "A data da reserva é obrigatória")]
        [DataType(DataType.Date)]
        [Display(Name = "Data da Reserva")]
        public DateTime DataReserva { get; set; }

        public DateTime? DeletedAt { get; set; }

        public static void OnCapacityReached(PacoteTuristico pacote, int reservasAtuais, string tipoAlerta)
        {
            var args = new CapacityEventArgs
            {
                PacoteTuristico = pacote,
                ReservasAtuais = reservasAtuais,
                CapacidadeMaxima = pacote.CapacidadeMaxima,
                TipoAlerta = tipoAlerta
            };

            CapacityReached?.Invoke(null, args);
        }
    }
}