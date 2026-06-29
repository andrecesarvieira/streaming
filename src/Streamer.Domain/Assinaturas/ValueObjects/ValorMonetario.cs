using Streamer.Domain.Core;

namespace Streamer.Domain.Assinaturas.ValueObjects
{
    public record ValorMonetario : ValueObject
    {
        public decimal Valor { get; private set; }

        private ValorMonetario()
        {
        }

        public ValorMonetario(decimal valor)
        {
            if (valor < 0)
                throw new ArgumentException("O valor monetario nao pode ser negativo.", nameof(valor));

            Valor = valor;
        }
    }
}
