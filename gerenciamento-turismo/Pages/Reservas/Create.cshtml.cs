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
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Email");
            ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo");
            return Page();
        }

        [BindProperty]
        public Reserva Reserva { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            // Validar se os IDs não são zero
            if (Reserva.ClienteId == 0)
            {
                ModelState.AddModelError("Reserva.ClienteId", "Selecione um cliente.");
            }

            if (Reserva.PacoteTuristicoId == 0)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Selecione um pacote turístico.");
            }

            // Limpar os objetos de navegação para evitar problemas com EF
            Reserva.Cliente = null!;
            Reserva.PacoteTuristico = null!;

            // Definir data automaticamente se não preenchida
            if (Reserva.DataReserva == DateTime.MinValue)
            {
                Reserva.DataReserva = DateTime.Now;
            }

            if (!ModelState.IsValid)
            {
                ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Email");
                ViewData["PacoteTuristicoId"] = new SelectList(_context.PacotesTuristicos, "Id", "Titulo");
                return Page();
            }

            _context.Reservas.Add(Reserva);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
