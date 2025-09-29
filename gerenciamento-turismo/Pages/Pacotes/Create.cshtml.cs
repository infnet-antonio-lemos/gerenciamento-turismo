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

namespace gerenciamento_turismo.Pages.Pacotes
{
    public class CreateModel : PageModel
    {
        private readonly gerenciamento_turismo.Data.GerenciamentoTurismoContext _context;

        public CreateModel(gerenciamento_turismo.Data.GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Destinos = await _context.Destinos
                .OrderBy(d => d.Pais)
                .ThenBy(d => d.Cidade)
                .ToListAsync();
                
            return Page();
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new List<int>();

        public List<Destino> Destinos { get; set; } = new List<Destino>();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!DestinosSelecionados.Any())
            {
                ModelState.AddModelError("DestinosSelecionados", "Selecione pelo menos um destino para o pacote");
            }

            if (!ModelState.IsValid)
            {
                Destinos = await _context.Destinos
                    .OrderBy(d => d.Pais)
                    .ThenBy(d => d.Cidade)
                    .ToListAsync();
                return Page();
            }

            try
            {
                _context.PacotesTuristicos.Add(PacoteTuristico);
                await _context.SaveChangesAsync();

                var destinosParaAssociar = await _context.Destinos
                    .Where(d => DestinosSelecionados.Contains(d.Id))
                    .ToListAsync();

                PacoteTuristico.Destinos = destinosParaAssociar;
                await _context.SaveChangesAsync();

                LoggingService.LogPacoteCreated(PacoteTuristico.Id, PacoteTuristico.Titulo);
                LoggingService.LogSystemOperation("DESTINOS_ASSOCIADOS", 
                    $"Pacote ID: {PacoteTuristico.Id}, Destinos: {string.Join(", ", destinosParaAssociar.Select(d => $"{d.Cidade}/{d.Pais}"))}");

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Erro ao criar o pacote. Tente novamente.");
                LoggingService.LogSystemOperation("ERRO_CRIAR_PACOTE", $"Erro: {ex.Message}");
                
                Destinos = await _context.Destinos
                    .OrderBy(d => d.Pais)
                    .ThenBy(d => d.Cidade)
                    .ToListAsync();
                return Page();
            }
        }
    }
}
