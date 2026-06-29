using Streamer.Domain.Core;

namespace Streamer.Domain.Usuarios.ValueObjects
{
    public record Email : ValueObject
    {
        public string Valor { get; private set; } = string.Empty;

        private Email()
        {
        }

        public Email(string valor)
        {
            Validar(valor);
            Valor = valor.Trim().ToLowerInvariant();
        }

        private static void Validar(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor) || !valor.Contains('@'))
                throw new ArgumentException("O e-mail do usuario e obrigatorio e deve ser valido.", nameof(valor));
        }

        public override string ToString() => Valor;
    }
}
