using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using gerenciamento_turismo.Data;
using gerenciamento_turismo.Models;

namespace gerenciamento_turismo.Pages.Pacotes
{
    public class DetailsModel : PageModel
    {
        private readonly gerenciamento_turismo.Data.GerenciamentoTurismoContext _context;

        public DetailsModel(gerenciamento_turismo.Data.GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (pacoteturistico == null)
            {
                return NotFound();
            }
            
            PacoteTuristico = pacoteturistico;
            return Page();
        }
    }
}
