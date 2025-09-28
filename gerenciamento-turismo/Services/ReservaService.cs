using gerenciamento_turismo.Models;
using gerenciamento_turismo.Data;
using Microsoft.EntityFrameworkCore;

namespace gerenciamento_turismo.Services
{
    public class ReservaService
    {
        private readonly GerenciamentoTurismoContext _context;

        public ReservaService(GerenciamentoTurismoContext context)
        {
            _context = context;
            
            Reserva.CapacityReached += LogCapacityAlert;
        }

        private static void LogCapacityAlert(object? sender, CapacityEventArgs e)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var mensagem = e.TipoAlerta switch
            {
                "QUASE_LOTADO" => $"[{timestamp}] ALERTA: Pacote '{e.PacoteTuristico.Titulo}' está quase lotado! ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                "LOTADO" => $"[{timestamp}] CRÍTICO: Pacote '{e.PacoteTuristico.Titulo}' atingiu capacidade máxima! ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                _ => $"[{timestamp}] INFO: Status do pacote '{e.PacoteTuristico.Titulo}': {e.ReservasAtuais}/{e.CapacidadeMaxima}"
            };
            
            Console.WriteLine(mensagem);
        }

        public async Task<Reserva> CreateReservaAsync(int clienteId, int pacoteTuristicoId)
        {
            var cliente = await _context.Clientes.FindAsync(clienteId);
            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == pacoteTuristicoId);

            if (cliente == null || pacote == null)
            {
                throw new ArgumentException("Cliente ou Pacote não encontrado");
            }

            if (pacote.Reservas.Count >= pacote.CapacidadeMaxima)
            {
                throw new InvalidOperationException("Pacote já atingiu sua capacidade máxima");
            }

            var reserva = new Reserva
            {
                ClienteId = clienteId,
                PacoteTuristicoId = pacoteTuristicoId,
                DataReserva = DateTime.Now
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            var novaQuantidade = pacote.Reservas.Count + 1;
            CheckCapacityAndTriggerEvent(pacote, novaQuantidade);

            LoggingService.LogReservaCreated(reserva.Id, cliente.Nome);

            return reserva;
        }

        private static void CheckCapacityAndTriggerEvent(PacoteTuristico pacote, int reservasAtuais)
        {
            var capacidade = pacote.CapacidadeMaxima;
            var percentualOcupacao = (double)reservasAtuais / capacidade;

            if (reservasAtuais >= capacidade)
            {
                Reserva.OnCapacityReached(pacote, reservasAtuais, "LOTADO");
            }
            else if (percentualOcupacao >= 0.8)
            {
                Reserva.OnCapacityReached(pacote, reservasAtuais, "QUASE_LOTADO");
            }
        }

        public async Task CheckAllPackagesCapacityAsync()
        {
            var pacotes = await GetPacotesWithCapacityInfoAsync();
            
            foreach (var pacote in pacotes)
            {
                CheckCapacityAndTriggerEvent(pacote, pacote.Reservas.Count);
            }
        }

        public async Task<List<PacoteTuristico>> GetPacotesWithCapacityInfoAsync()
        {
            return await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .OrderBy(p => p.Titulo)
                .ToListAsync();
        }

        public async Task<List<PacoteTuristico>> GetPacotesComCapacidadeAtingidaAsync()
        {
            var pacotes = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .ToListAsync();

            return pacotes.Where(p => p.Reservas.Count >= p.CapacidadeMaxima).ToList();
        }

        public async Task<List<PacoteTuristico>> GetPacotesQuaseLotadosAsync()
        {
            var pacotes = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .ToListAsync();

            return pacotes.Where(p => p.Reservas.Count >= (p.CapacidadeMaxima * 0.8) && p.Reservas.Count < p.CapacidadeMaxima).ToList();
        }
    }
}