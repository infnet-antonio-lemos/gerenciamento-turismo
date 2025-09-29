using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gerenciamento_turismo.Models;
using gerenciamento_turismo.Data;
using gerenciamento_turismo.Services;

namespace gerenciamento_turismo.Pages.Viagens
{
    public class CreateViagemCompletaModel : PageModel
    {
        private readonly GerenciamentoTurismoContext _context;

        public CreateViagemCompletaModel(GerenciamentoTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ViagemCompleta ViagemCompleta { get; set; } = new ViagemCompleta();

        public bool CadastroRealizado { get; set; } = false;
        public string MensagemSucesso { get; set; } = string.Empty;
        public string MensagemErro { get; set; } = string.Empty;

        public void OnGet()
        {
            ViagemCompleta.DataInicio = DateTime.Now.AddDays(7);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Validações customizadas
                if (ViagemCompleta.DataInicio < DateTime.Now.Date)
                {
                    ModelState.AddModelError("ViagemCompleta.DataInicio", 
                        "A data de início não pode ser no passado");
                }

                // Validar campos de destino (sempre obrigatórios)
                if (string.IsNullOrWhiteSpace(ViagemCompleta.CidadeDestino))
                {
                    ModelState.AddModelError("ViagemCompleta.CidadeDestino", "A cidade é obrigatória");
                }
                
                if (string.IsNullOrWhiteSpace(ViagemCompleta.PaisDestino))
                {
                    ModelState.AddModelError("ViagemCompleta.PaisDestino", "O país é obrigatório");
                }

                if (!ModelState.IsValid)
                {
                    return Page();
                }

                // 1. Criar ou buscar cliente
                var clienteExistente = await _context.Clientes
                    .FirstOrDefaultAsync(c => c.Email == ViagemCompleta.EmailCliente);

                Cliente cliente;
                bool clienteNovo = false;
                if (clienteExistente == null)
                {
                    cliente = new Cliente
                    {
                        Nome = ViagemCompleta.NomeCliente,
                        Email = ViagemCompleta.EmailCliente
                    };
                    _context.Clientes.Add(cliente);
                    clienteNovo = true;
                }
                else
                {
                    cliente = clienteExistente;
                    cliente.Nome = ViagemCompleta.NomeCliente;
                }

                // 2. Sempre criar novo destino
                var destino = new Destino
                {
                    Cidade = ViagemCompleta.CidadeDestino,
                    Pais = ViagemCompleta.PaisDestino
                };
                _context.Destinos.Add(destino);

                // Salvar cliente e destino primeiro para obter IDs
                await _context.SaveChangesAsync();

                // Log das criações
                if (clienteNovo)
                {
                    LoggingService.LogClienteCreated(cliente.Id, cliente.Nome);
                }
                LoggingService.LogDestinoCreated(destino.Id, destino.Cidade, destino.Pais);

                // 3. Criar pacote turístico
                var pacote = new PacoteTuristico
                {
                    Titulo = ViagemCompleta.TituloPacote,
                    DataInicio = ViagemCompleta.DataInicio,
                    CapacidadeMaxima = ViagemCompleta.CapacidadeMaxima,
                    Preco = ViagemCompleta.Preco
                };

                _context.PacotesTuristicos.Add(pacote);
                await _context.SaveChangesAsync();

                // Log da criação do pacote
                LoggingService.LogPacoteCreated(pacote.Id, pacote.Titulo);

                // 4. Associar destino ao pacote
                pacote.Destinos.Add(destino);
                await _context.SaveChangesAsync();

                // 5. Criar reserva
                var reserva = new Reserva
                {
                    ClienteId = cliente.Id,
                    PacoteTuristicoId = pacote.Id,
                    DataReserva = DateTime.Now,
                    Cliente = null,
                    PacoteTuristico = null
                };

                _context.Reservas.Add(reserva);
                await _context.SaveChangesAsync();

                // Log da criação da reserva
                LoggingService.LogReservaCreated(reserva.Id, cliente.Nome);

                // Log geral da viagem completa
                LoggingService.LogSystemOperation("VIAGEM_COMPLETA_CRIADA", 
                    $"Cliente: {cliente.Nome}, Pacote: {pacote.Titulo}, Destino: {destino.Cidade}/{destino.Pais}");

                // Sucesso
                CadastroRealizado = true;
                
                MensagemSucesso = $"Viagem completa cadastrada com sucesso! " +
                                 $"Cliente: {cliente.Nome}, " +
                                 $"Pacote: {pacote.Titulo}, " +
                                 $"Destino: {destino.Cidade}, {destino.Pais}, " +
                                 $"Capacidade: {pacote.CapacidadeMaxima} pessoas";

                // Limpar formulário
                ViagemCompleta = new ViagemCompleta
                {
                    DataInicio = DateTime.Now.AddDays(7)
                };

                return Page();
            }
            catch (Exception ex)
            {
                MensagemErro = $"Erro ao cadastrar viagem: {ex.Message}";
                LoggingService.LogSystemOperation("ERRO_VIAGEM_COMPLETA", $"Erro: {ex.Message}");
                return Page();
            }
        }
    }
}