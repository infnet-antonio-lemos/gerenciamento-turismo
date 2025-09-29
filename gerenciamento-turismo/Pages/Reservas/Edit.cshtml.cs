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
    public class EditModel : PageModel
    {
        private readonly gerenciamento_turismo.Data.GerenciamentoTurismoContext _context;

        public EditModel(gerenciamento_turismo.Data.GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reserva Reserva { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas.FirstOrDefaultAsync(m => m.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }
            
            Reserva = reserva;
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", Reserva.ClienteId);
            ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", Reserva.PacoteTuristicoId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Obter a reserva original para comparações
            var reservaOriginal = await _context.Reservas
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == Reserva.Id);

            if (reservaOriginal == null)
            {
                return NotFound();
            }

            // Validações customizadas
            if (Reserva.DataReserva.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("Reserva.DataReserva", "A data da reserva não pode ser no passado");
            }

            // Verificar se o pacote existe e não está deletado
            var pacote = await _context.PacotesTuristicos
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Pacote turístico não encontrado");
            }
            else if (pacote.DataInicio.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Não é possível alterar reserva para pacotes já iniciados");
            }

            // Verificar se o cliente existe
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == Reserva.ClienteId);

            if (cliente == null)
            {
                ModelState.AddModelError("Reserva.ClienteId", "Cliente não encontrado");
            }

            // Se mudou o pacote, verificar capacidade
            if (pacote != null && Reserva.PacoteTuristicoId != reservaOriginal.PacoteTuristicoId)
            {
                var reservasExistentes = await _context.Reservas
                    .CountAsync(r => r.PacoteTuristicoId == Reserva.PacoteTuristicoId);

                if (reservasExistentes >= pacote.CapacidadeMaxima)
                {
                    ModelState.AddModelError("Reserva.PacoteTuristicoId", 
                        $"Pacote lotado. Capacidade máxima: {pacote.CapacidadeMaxima} pessoas");
                }
            }

            // Se mudou cliente ou pacote, verificar duplicação
            if (Reserva.ClienteId != reservaOriginal.ClienteId || 
                Reserva.PacoteTuristicoId != reservaOriginal.PacoteTuristicoId)
            {
                var reservaDuplicada = await _context.Reservas
                    .AnyAsync(r => r.Id != Reserva.Id && 
                                   r.ClienteId == Reserva.ClienteId && 
                                   r.PacoteTuristicoId == Reserva.PacoteTuristicoId);

                if (reservaDuplicada)
                {
                    ModelState.AddModelError("Reserva.ClienteId", "Este cliente já possui reserva para este pacote");
                }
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

            _context.Attach(Reserva).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                
                // Log da edição
                LoggingService.LogSystemOperation("RESERVA_EDITADA", 
                    $"ID: {Reserva.Id}, Cliente: {cliente?.Nome ?? "Desconhecido"}");

                return RedirectToPage("./Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaExists(Reserva.Id))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "A reserva foi modificada por outro usuário. Recarregue a página e tente novamente.");
                    
                    ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", Reserva.ClienteId);
                    ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", Reserva.PacoteTuristicoId);
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Erro ao atualizar a reserva. Tente novamente.");
                LoggingService.LogSystemOperation("ERRO_EDITAR_RESERVA", $"ID: {Reserva.Id}, Erro: {ex.Message}");
                
                ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", Reserva.ClienteId);
                ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", Reserva.PacoteTuristicoId);
                return Page();
            }
        }

        private bool ReservaExists(int id)
        {
            return _context.Reservas.Any(e => e.Id == id);
        }
    }
}
