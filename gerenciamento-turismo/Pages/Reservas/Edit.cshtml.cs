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

            var reserva =  await _context.Reservas.FirstOrDefaultAsync(m => m.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }
            Reserva = reserva;
           ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Email");
           ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Reserva.Cliente = null!;
            Reserva.PacoteTuristico = null!;

            if (!ModelState.IsValid)
            {
                ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Email");
                ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo");
                return Page();
            }

            _context.Attach(Reserva).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                
                var cliente = await _context.Clientes.FindAsync(Reserva.ClienteId);
                LoggingService.LogSystemOperation("RESERVA_EDITADA", $"ID: {Reserva.Id}, Cliente: {cliente?.Nome ?? "Desconhecido"}");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaExists(Reserva.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ReservaExists(int id)
        {
            return _context.Reservas.Any(e => e.Id == id);
        }
    }
}
