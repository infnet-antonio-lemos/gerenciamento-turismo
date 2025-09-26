using gerenciamento_turismo.Models;

namespace gerenciamento_turismo.Services
{
    public delegate decimal CalculateDelegate(decimal valor);

    public class DescontoService
    {
        public static decimal AplicarDesconto10(decimal valor)
        {
            return valor * 0.9m;
        }

        public static decimal CalcularComDesconto(decimal valorOriginal, CalculateDelegate calcularDesconto)
        {
            return calcularDesconto(valorOriginal);
        }

        public static decimal CalcularPrecoComDesconto(PacoteTuristico pacote)
        {
            CalculateDelegate desconto = AplicarDesconto10;
            return CalcularComDesconto(pacote.Preco, desconto);
        }
    }
}