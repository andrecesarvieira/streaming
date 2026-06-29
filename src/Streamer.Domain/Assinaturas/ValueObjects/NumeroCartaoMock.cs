using Streamer.Domain.Core;

namespace Streamer.Domain.Assinaturas.ValueObjects
{
    public record NumeroCartaoMock : ValueObject
    {
        public string Valor { get; private set; } = string.Empty;

        private NumeroCartaoMock()
        {
        }

        public NumeroCartaoMock(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("O numero do cartao mockado e obrigatorio.", nameof(valor));

            Valor = valor.Trim();
        }

        public bool TerminaComNumeroPar()
        {
            var ultimoDigito = Valor.Where(char.IsDigit).LastOrDefault();
            return ultimoDigito != default && (ultimoDigito - '0') % 2 == 0;
        }
    }
}
