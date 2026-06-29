using FluentAssertions;
using Streamer.Domain.Usuarios.Factories;
using Streamer.Domain.Usuarios.ValueObjects;
using Xunit;

namespace Streamer.Tests
{
    public class UsuarioTests
    {
        [Fact]
        public void CriarUsuario_ComDadosValidos_DeveCriarUsuario()
        {
            var usuario = UsuarioFactory.CriarUsuario("Maria", "maria@teste.com", "123456");

            usuario.Nome.Should().Be("Maria");
            usuario.Email.Valor.Should().Be("maria@teste.com");
            usuario.SenhaConfere("123456").Should().BeTrue();
        }

        [Fact]
        public void CriarUsuario_ComNomeVazio_DeveLancarExcecao()
        {
            var acao = () => UsuarioFactory.CriarUsuario("", "maria@teste.com", "123456");

            acao.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void CriarEmail_ComEmailInvalido_DeveLancarExcecao()
        {
            var acao = () => new Email("email-invalido");

            acao.Should().Throw<ArgumentException>();
        }
    }
}
