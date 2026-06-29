using FluentAssertions;
using Moq;
using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Enums;
using Streamer.Domain.Assinaturas.Repositories;
using Streamer.Domain.Assinaturas.Services;
using Streamer.Domain.Assinaturas.ValueObjects;
using Xunit;

namespace Streamer.Tests
{
    public class PagamentoTests
    {
        [Fact]
        public void NumeroCartaoMock_TerminadoEmPar_DeveRetornarVerdadeiro()
        {
            var numero = new NumeroCartaoMock("1111 1111 1111 2222");

            numero.TerminaComNumeroPar().Should().BeTrue();
        }

        [Fact]
        public async Task AutorizarCompra_ComPlanoIndividual_DeveAutorizarEAdicionarAssinatura()
        {
            var usuarioId = Guid.NewGuid();
            var plano = new PlanoAssinatura("Individual", new ValorMonetario(19.90m), "Plano individual");
            var repository = new Mock<IAssinaturaRepository>();
            repository.Setup(item => item.ListarAssinaturasAtivas(usuarioId))
                .ReturnsAsync(Array.Empty<Assinatura>());

            var servico = new ServicoDeAutorizacaoPagamento(repository.Object);

            var transacao = await servico.AutorizarCompra(usuarioId, plano, new NumeroCartaoMock("0000"));

            transacao.Status.Should().Be(StatusPagamento.Autorizado);
            repository.Verify(item => item.AdicionarAssinatura(It.IsAny<Assinatura>()), Times.Once);
            repository.Verify(item => item.AdicionarTransacao(transacao), Times.Once);
        }

        [Fact]
        public async Task AutorizarCompra_ComPlanoPremium_DeveNegar()
        {
            var usuarioId = Guid.NewGuid();
            var plano = new PlanoAssinatura("Premium", new ValorMonetario(29.90m), "Plano premium");
            var repository = new Mock<IAssinaturaRepository>();

            var servico = new ServicoDeAutorizacaoPagamento(repository.Object);

            var transacao = await servico.AutorizarCompra(usuarioId, plano, new NumeroCartaoMock("0000"));

            transacao.Status.Should().Be(StatusPagamento.Negado);
            repository.Verify(item => item.AdicionarAssinatura(It.IsAny<Assinatura>()), Times.Never);
            repository.Verify(item => item.AdicionarTransacao(transacao), Times.Once);
        }
    }
}
