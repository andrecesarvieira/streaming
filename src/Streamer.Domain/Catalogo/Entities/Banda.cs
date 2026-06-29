using Streamer.Domain.Core;

namespace Streamer.Domain.Catalogo.Entities
{
    public record Banda : Entity
    {
        public string Nome { get; private set; } = string.Empty;
        public string Descricao { get; private set; } = string.Empty;

        private Banda()
        {
        }

        public Banda(string nome, string descricao)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da banda e obrigatorio.", nameof(nome));

            Nome = nome.Trim();
            Descricao = descricao.Trim();
        }
    }
}
