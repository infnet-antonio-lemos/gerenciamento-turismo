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
    public class EditModel : PageModel
    {
        private readonly gerenciamento_turismo.Data.GerenciamentoTurismoContext _context;

        public EditModel(gerenciamento_turismo.Data.GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new List<int>();

        public List<Destino> Destinos { get; set; } = new List<Destino>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (pacoteturistico == null)
            {
                return NotFound();
            }

            PacoteTuristico = pacoteturistico;
            
            // Carregar todos os destinos
            Destinos = await _context.Destinos
                .OrderBy(d => d.Pais)
                .ThenBy(d => d.Cidade)
                .ToListAsync();

            // Pré-selecionar destinos já associados ao pacote
            DestinosSelecionados = PacoteTuristico.Destinos.Select(d => d.Id).ToList();

            return Page();
        }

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
                // Carregar o pacote com destinos atuais
                var pacoteExistente = await _context.PacotesTuristicos
                    .Include(p => p.Destinos)
                    .FirstOrDefaultAsync(p => p.Id == PacoteTuristico.Id);

                if (pacoteExistente == null)
                {
                    return NotFound();
                }

                // Atualizar propriedades básicas
                pacoteExistente.Titulo = PacoteTuristico.Titulo;
                pacoteExistente.DataInicio = PacoteTuristico.DataInicio;
                pacoteExistente.CapacidadeMaxima = PacoteTuristico.CapacidadeMaxima;
                pacoteExistente.Preco = PacoteTuristico.Preco;

                // Remover destinos que não estão mais selecionados
                var destinosParaRemover = pacoteExistente.Destinos
                    .Where(d => !DestinosSelecionados.Contains(d.Id))
                    .ToList();

                foreach (var destino in destinosParaRemover)
                {
                    pacoteExistente.Destinos.Remove(destino);
                }

                // Adicionar novos destinos selecionados
                var destinosAtuais = pacoteExistente.Destinos.Select(d => d.Id).ToList();
                var novosDestinosIds = DestinosSelecionados.Except(destinosAtuais).ToList();

                if (novosDestinosIds.Any())
                {
                    var novosDestinos = await _context.Destinos
                        .Where(d => novosDestinosIds.Contains(d.Id))
                        .ToListAsync();

                    foreach (var destino in novosDestinos)
                    {
                        pacoteExistente.Destinos.Add(destino);
                    }
                }

                await _context.SaveChangesAsync();
                
                LoggingService.LogSystemOperation("PACOTE_EDITADO", $"ID: {PacoteTuristico.Id}, Título: {PacoteTuristico.Titulo}");
                LoggingService.LogSystemOperation("DESTINOS_ATUALIZADOS", 
                    $"Pacote ID: {PacoteTuristico.Id}, Destinos: {string.Join(", ", pacoteExistente.Destinos.Select(d => $"{d.Cidade}/{d.Pais}"))}");

                return RedirectToPage("./Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PacoteTuristicoExists(PacoteTuristico.Id))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "O pacote foi modificado por outro usuário. Recarregue a página e tente novamente.");
                    
                    Destinos = await _context.Destinos
                        .OrderBy(d => d.Pais)
                        .ThenBy(d => d.Cidade)
                        .ToListAsync();
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Erro ao atualizar o pacote. Tente novamente.");
                LoggingService.LogSystemOperation("ERRO_EDITAR_PACOTE", $"ID: {PacoteTuristico.Id}, Erro: {ex.Message}");
                
                Destinos = await _context.Destinos
                    .OrderBy(d => d.Pais)
                    .ThenBy(d => d.Cidade)
                    .ToListAsync();
                return Page();
            }
        }

        private bool PacoteTuristicoExists(int id)
        {
            return _context.PacotesTuristicos.Any(e => e.Id == id);
        }
    }
}
