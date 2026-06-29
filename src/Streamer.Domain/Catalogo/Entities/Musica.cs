using Streamer.Domain.Core;

namespace Streamer.Domain.Catalogo.Entities
{
    public record Musica : Entity
    {
        public string Titulo { get; private set; } = string.Empty;
        public int DuracaoEmSegundos { get; private set; }
        public Guid BandaId { get; private set; }
        public Guid AlbumId { get; private set; }

        private Musica()
        {
        }

        public Musica(string titulo, int duracaoEmSegundos, Guid bandaId, Guid albumId)
        {
            Validar(titulo, duracaoEmSegundos, bandaId, albumId);

            Titulo = titulo.Trim();
            DuracaoEmSegundos = duracaoEmSegundos;
            BandaId = bandaId;
            AlbumId = albumId;
        }

        private static void Validar(string titulo, int duracaoEmSegundos, Guid bandaId, Guid albumId)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O titulo da musica e obrigatorio.", nameof(titulo));
            if (duracaoEmSegundos <= 0)
                throw new ArgumentException("A duracao da musica deve ser positiva.", nameof(duracaoEmSegundos));
            if (bandaId == Guid.Empty)
                throw new ArgumentException("A banda da musica e obrigatoria.", nameof(bandaId));
            if (albumId == Guid.Empty)
                throw new ArgumentException("O album da musica e obrigatorio.", nameof(albumId));
        }
    }
}
