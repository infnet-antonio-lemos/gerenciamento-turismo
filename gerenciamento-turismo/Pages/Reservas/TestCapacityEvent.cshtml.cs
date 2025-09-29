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
            
            Reserva.CapacityReached += CaptureAlert;
        }

        [BindProperty]
        public int SelectedClienteId { get; set; }

        [BindProperty]
        public int SelectedPacoteId { get; set; }

        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new List<PacoteTuristico>();
        public string Message { get; set; } = string.Empty;
        public List<string> Alertas => _alertas.ToList();

        private static void CaptureAlert(object? sender, CapacityEventArgs e)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var mensagem = e.TipoAlerta switch
            {
                "QUASE_LOTADO" => $"[{timestamp}] ALERTA: {e.PacoteTuristico.Titulo} está quase lotado ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                "LOTADO" => $"[{timestamp}] CRITICO: {e.PacoteTuristico.Titulo} atingiu capacidade máxima ({e.ReservasAtuais}/{e.CapacidadeMaxima})",
                _ => $"[{timestamp}] INFO: {e.PacoteTuristico.Titulo}: {e.ReservasAtuais}/{e.CapacidadeMaxima}"
            };
            
            _alertas.Insert(0, mensagem);
            
            if (_alertas.Count > 5)
            {
                _alertas.RemoveRange(5, _alertas.Count - 5);
            }
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
            await _reservaService.CheckAllPackagesCapacityAsync();
        }

        public async Task<IActionResult> OnPostCreateReservaAsync()
        {
            if (SelectedClienteId == 0 || SelectedPacoteId == 0)
            {
                Message = "Selecione um cliente e um pacote turístico.";
                await LoadDataAsync();
                return Page();
            }

            try
            {
                await _reservaService.CreateReservaAsync(SelectedClienteId, SelectedPacoteId);
                Message = "Reserva criada com sucesso!";
                
                SelectedClienteId = 0;
                SelectedPacoteId = 0;
            }
            catch (InvalidOperationException ex)
            {
                Message = $"Erro: {ex.Message}";
            }
            catch (Exception ex)
            {
                Message = $"Erro inesperado: {ex.Message}";
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
            PacotesTuristicos = await _reservaService.GetPacotesWithCapacityInfoAsync();
        }
    }
}