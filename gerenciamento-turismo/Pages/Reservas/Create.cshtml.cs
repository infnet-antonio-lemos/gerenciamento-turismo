using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gerenciamento_turismo.Data;
using gerenciamento_turismo.Models;
using gerenciamento_turismo.Services;

namespace gerenciamento_turismo.Pages.Reservas
{
    public class CreateModel : PageModel
    {
        private readonly gerenciamento_turismo.Data.GerenciamentoTurismoContext _context;

        public CreateModel(gerenciamento_turismo.Data.GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            Reserva = new Reserva
            {
                DataReserva = DateTime.Now.Date
            };
            
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome");
            ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo");
            return Page();
        }

        [BindProperty]
        public Reserva Reserva { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (Reserva.DataReserva.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("Reserva.DataReserva", "A data da reserva não pode ser no passado");
            }

            var pacote = await _context.PacotesTuristicos
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Pacote turístico não encontrado");
            }
            else if (pacote.DataInicio.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Não é possível fazer reserva para pacotes já iniciados");
            }

            // Verificar se o cliente existe
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == Reserva.ClienteId);

            if (cliente == null)
            {
                ModelState.AddModelError("Reserva.ClienteId", "Cliente não encontrado");
            }

            // Verificar capacidade do pacote
            if (pacote != null)
            {
                var reservasExistentes = await _context.Reservas
                    .CountAsync(r => r.PacoteTuristicoId == Reserva.PacoteTuristicoId);

                if (reservasExistentes >= pacote.CapacidadeMaxima)
                {
                    ModelState.AddModelError("Reserva.PacoteTuristicoId", 
                        $"Pacote lotado. Capacidade máxima: {pacote.CapacidadeMaxima} pessoas");
                }
            }

            // Verificar se o cliente já tem reserva para este pacote
            var reservaExistente = await _context.Reservas
                .AnyAsync(r => r.ClienteId == Reserva.ClienteId && r.PacoteTuristicoId == Reserva.PacoteTuristicoId);

            if (reservaExistente)
            {
                ModelState.AddModelError("Reserva.ClienteId", "Este cliente já possui reserva para este pacote");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", Reserva.ClienteId);
                ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", Reserva.PacoteTuristicoId);
                return Page();
            }

            // Limpar objetos de navegação
            Reserva.Cliente = null!;
            Reserva.PacoteTuristico = null!;

            try
            {
                _context.Reservas.Add(Reserva);
                await _context.SaveChangesAsync();

                // Log da criação
                LoggingService.LogReservaCreated(Reserva.Id, cliente?.Nome ?? "Desconhecido");

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Erro ao criar a reserva. Tente novamente.");
                LoggingService.LogSystemOperation("ERRO_CRIAR_RESERVA", $"Erro: {ex.Message}");
                
                ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", Reserva.ClienteId);
                ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", Reserva.PacoteTuristicoId);
                return Page();
            }
        }
    }
}
