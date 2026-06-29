using FluentAssertions;
using Streamer.Domain.Playlists.Entities;
using Xunit;

namespace Streamer.Tests
{
    public class PlaylistTests
    {
        [Fact]
        public void AdicionarMusica_DeveAdicionarApenasUmaVez()
        {
            var musicaId = Guid.NewGuid();
            var playlist = new Playlist("Favoritas", Guid.NewGuid());

            playlist.AdicionarMusica(musicaId);
            playlist.AdicionarMusica(musicaId);

            playlist.MusicasIds.Should().ContainSingle().Which.Should().Be(musicaId);
        }

        [Fact]
        public void Renomear_DeveAtualizarNome()
        {
            var playlist = new Playlist("Favoritas", Guid.NewGuid());

            playlist.Renomear("Domingo");

            playlist.Nome.Should().Be("Domingo");
        }

        [Fact]
        public void RemoverMusica_DeveRetirarMusicaDaPlaylist()
        {
            var musicaId = Guid.NewGuid();
            var playlist = new Playlist("Favoritas", Guid.NewGuid());

            playlist.AdicionarMusica(musicaId);
            playlist.RemoverMusica(musicaId);

            playlist.MusicasIds.Should().BeEmpty();
        }
    }
}
