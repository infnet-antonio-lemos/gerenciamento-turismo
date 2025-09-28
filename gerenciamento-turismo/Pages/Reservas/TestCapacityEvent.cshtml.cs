using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using gerenciamento_turismo.Services;
using gerenciamento_turismo.Models;
using gerenciamento_turismo.Data;
using Microsoft.EntityFrameworkCore;

namespace gerenciamento_turismo.Pages.Reservas
{
    public class TestCapacityEventModel : PageModel
    {
        private readonly ReservaService _reservaService;
        private readonly GerenciamentoTurismoContext _context;
        private static readonly List<string> _alertas = new List<string>();

        public TestCapacityEventModel(ReservaService reservaService, GerenciamentoTurismoContext context)
        {
            _reservaService = reservaService;
            _context = context;
            
            // Registrar delegate para capturar alertas na UI
            Reserva.CapacityReached += CaptureAlert;
        }

        [BindProperty]
        public int SelectedClienteId { get; set; }

        [BindProperty]
        public int SelectedPacoteId { get; set; }

        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new List<PacoteTuristico>();
        public List<PacoteTuristico> PacotesLotados { get; set; } = new List<PacoteTuristico>();
        public List<PacoteTuristico> PacotesQuaseLotados { get; set; } = new List<PacoteTuristico>();
        public string Message { get; set; } = string.Empty;
        public List<string> Alertas => _alertas.ToList();

        // Delegate estático para capturar alertas na UI
        private static void CaptureAlert(object? sender, CapacityEventArgs e)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var emoji = e.TipoAlerta switch
            {
                "QUASE_LOTADO" => "??",
                "LOTADO" => "??",
                _ => "??"
            };
            
            var mensagem = e.TipoAlerta switch
            {
                "QUASE_LOTADO" => $"[{timestamp}] {emoji} {e.PacoteTuristico.Titulo} está quase lotado ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                "LOTADO" => $"[{timestamp}] {emoji} {e.PacoteTuristico.Titulo} atingiu capacidade máxima ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                _ => $"[{timestamp}] {emoji} {e.PacoteTuristico.Titulo}: {e.ReservasAtuais}/{e.CapacidadeMaxima}"
            };
            
            _alertas.Insert(0, mensagem); // Inserir no início da lista (mais recente primeiro)
            
            // Manter apenas os últimos 10 alertas
            if (_alertas.Count > 10)
            {
                _alertas.RemoveRange(10, _alertas.Count - 10);
            }

            // Log adicional no console para demonstração
            Console.WriteLine($"?? EVENTO DISPARADO: {mensagem}");
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
            
            // Verificar capacidade de todos os pacotes ao carregar a página
            Console.WriteLine("?? Verificando capacidade de todos os pacotes...");
            await _reservaService.CheckAllPackagesCapacityAsync();
        }

        public async Task<IActionResult> OnPostCreateReservaAsync()
        {
            if (SelectedClienteId == 0 || SelectedPacoteId == 0)
            {
                Message = "? Selecione um cliente e um pacote turístico.";
                await LoadDataAsync();
                return Page();
            }

            try
            {
                var cliente = await _context.Clientes.FindAsync(SelectedClienteId);
                var pacote = await _context.PacotesTuristicos
                    .Include(p => p.Reservas)
                    .FirstOrDefaultAsync(p => p.Id == SelectedPacoteId);

                Console.WriteLine($"?? Tentando criar reserva para {cliente?.Nome} no pacote {pacote?.Titulo}");
                Console.WriteLine($"?? Capacidade atual: {pacote?.Reservas.Count}/{pacote?.CapacidadeMaxima}");

                await _reservaService.CreateReservaAsync(SelectedClienteId, SelectedPacoteId);
                Message = "? Reserva criada com sucesso! Evento de capacidade verificado automaticamente.";
                
                // Reset selections
                SelectedClienteId = 0;
                SelectedPacoteId = 0;
            }
            catch (InvalidOperationException ex)
            {
                Message = $"?? Erro: {ex.Message}";
                Console.WriteLine($"? Erro ao criar reserva: {ex.Message}");
            }
            catch (Exception ex)
            {
                Message = $"?? Erro inesperado: {ex.Message}";
                Console.WriteLine($"?? Erro inesperado: {ex.Message}");
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
            PacotesTuristicos = await _reservaService.GetPacotesWithCapacityInfoAsync();
            PacotesLotados = await _reservaService.GetPacotesComCapacidadeAtingidaAsync();
            PacotesQuaseLotados = await _reservaService.GetPacotesQuaseLotadosAsync();
            
            Console.WriteLine($"?? Carregados: {Clientes.Count} clientes, {PacotesTuristicos.Count} pacotes");
            Console.WriteLine($"?? Pacotes lotados: {PacotesLotados.Count}, Quase lotados: {PacotesQuaseLotados.Count}");
        }
    }
}