using FluentAssertions;
using Streamer.Domain.Catalogo.Entities;
using Xunit;

namespace Streamer.Tests
{
    public class CatalogoTests
    {
        [Fact]
        public void CriarMusica_ComDadosValidos_DeveCriarMusica()
        {
            var bandaId = Guid.NewGuid();
            var albumId = Guid.NewGuid();

            var musica = new Musica("Build Verde", 184, bandaId, albumId);

            musica.Titulo.Should().Be("Build Verde");
            musica.DuracaoEmSegundos.Should().Be(184);
        }

        [Fact]
        public void CriarMusica_ComDuracaoInvalida_DeveLancarExcecao()
        {
            var acao = () => new Musica("Build Verde", 0, Guid.NewGuid(), Guid.NewGuid());

            acao.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void CriarBanda_ComNomeVazio_DeveLancarExcecao()
        {
            var acao = () => new Banda("", "Descricao");

            acao.Should().Throw<ArgumentException>();
        }
    }
}
