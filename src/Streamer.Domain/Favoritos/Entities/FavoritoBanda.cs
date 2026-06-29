using Streamer.Domain.Core;

namespace Streamer.Domain.Favoritos.Entities
{
    public record FavoritoBanda : Entity
    {
        public Guid UsuarioId { get; private set; }
        public Guid BandaId { get; private set; }

        private FavoritoBanda()
        {
        }

        public FavoritoBanda(Guid usuarioId, Guid bandaId)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("O usuario do favorito e obrigatorio.", nameof(usuarioId));
            if (bandaId == Guid.Empty)
                throw new ArgumentException("A banda favorita e obrigatoria.", nameof(bandaId));

            UsuarioId = usuarioId;
            BandaId = bandaId;
        }
    }
}
