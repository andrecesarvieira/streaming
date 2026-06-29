using Streamer.Domain.Core;

namespace Streamer.Domain.Playlists.Entities
{
    public record Playlist : Entity
    {
        private readonly List<Guid> _musicasIds = [];

        public string Nome { get; private set; } = string.Empty;
        public Guid UsuarioId { get; private set; }
        public DateTime CriadaEm { get; private set; } = DateTime.UtcNow;
        public IReadOnlyCollection<Guid> MusicasIds => _musicasIds.AsReadOnly();

        private Playlist()
        {
        }

        public Playlist(string nome, Guid usuarioId)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da playlist e obrigatorio.", nameof(nome));
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("O usuario da playlist e obrigatorio.", nameof(usuarioId));

            Nome = nome.Trim();
            UsuarioId = usuarioId;
        }

        public void AdicionarMusica(Guid musicaId)
        {
            if (musicaId == Guid.Empty)
                throw new ArgumentException("A musica e obrigatoria.", nameof(musicaId));
            if (!_musicasIds.Contains(musicaId))
                _musicasIds.Add(musicaId);
        }

        public void Renomear(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da playlist e obrigatorio.", nameof(nome));

            Nome = nome.Trim();
        }

        public void RemoverMusica(Guid musicaId)
        {
            if (musicaId == Guid.Empty)
                throw new ArgumentException("A musica e obrigatoria.", nameof(musicaId));

            _musicasIds.Remove(musicaId);
        }
    }
}
