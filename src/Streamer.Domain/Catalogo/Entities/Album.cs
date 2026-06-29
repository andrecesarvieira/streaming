using Streamer.Domain.Core;

namespace Streamer.Domain.Catalogo.Entities
{
    public record Album : Entity
    {
        public string Titulo { get; private set; } = string.Empty;
        public int AnoLancamento { get; private set; }
        public Guid BandaId { get; private set; }

        private Album()
        {
        }

        public Album(string titulo, int anoLancamento, Guid bandaId)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O titulo do album e obrigatorio.", nameof(titulo));
            if (bandaId == Guid.Empty)
                throw new ArgumentException("A banda do album e obrigatoria.", nameof(bandaId));

            Titulo = titulo.Trim();
            AnoLancamento = anoLancamento;
            BandaId = bandaId;
        }
    }
}
