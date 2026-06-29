using Streamer.Domain.Core;

namespace Streamer.Domain.Favoritos.Entities
{
    public record FavoritoMusica : Entity
    {
        public Guid UsuarioId { get; private set; }
        public Guid MusicaId { get; private set; }

        private FavoritoMusica()
        {
        }

        public FavoritoMusica(Guid usuarioId, Guid musicaId)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("O usuario do favorito e obrigatorio.", nameof(usuarioId));
            if (musicaId == Guid.Empty)
                throw new ArgumentException("A musica favorita e obrigatoria.", nameof(musicaId));

            UsuarioId = usuarioId;
            MusicaId = musicaId;
        }
    }
}
