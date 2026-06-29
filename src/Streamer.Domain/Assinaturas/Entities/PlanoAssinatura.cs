using Streamer.Domain.Assinaturas.ValueObjects;
using Streamer.Domain.Core;

namespace Streamer.Domain.Assinaturas.Entities
{
    public record PlanoAssinatura : Entity
    {
        public string Nome { get; private set; } = string.Empty;
        public ValorMonetario Preco { get; private set; } = new(0);
        public string Descricao { get; private set; } = string.Empty;

        private PlanoAssinatura()
        {
        }

        public PlanoAssinatura(string nome, ValorMonetario preco, string descricao)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do plano e obrigatorio.", nameof(nome));

            Nome = nome.Trim();
            Preco = preco;
            Descricao = descricao.Trim();
        }
    }
}
