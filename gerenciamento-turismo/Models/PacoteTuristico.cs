namespace gerenciamento_turismo.Models
{
    public class PacoteTuristico : ISoftDelete
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public int CapacidadeMaxima { get; set; }
        public decimal Preco { get; set; }
        public List<Destino> Destinos { get; set; } = new List<Destino>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public DateTime? DeletedAt { get; set; }
    }
}