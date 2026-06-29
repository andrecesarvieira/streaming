using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Repositories;
using Streamer.Domain.Assinaturas.ValueObjects;

namespace Streamer.Domain.Assinaturas.Services
{
    public class ServicoDeAutorizacaoPagamento
    {
        private readonly IAssinaturaRepository _assinaturaRepository;

        public ServicoDeAutorizacaoPagamento(IAssinaturaRepository assinaturaRepository)
        {
            _assinaturaRepository = assinaturaRepository;
        }

        public async Task<TransacaoPagamento> AutorizarCompra(Guid usuarioId, PlanoAssinatura plano, NumeroCartaoMock numeroCartaoMock)
        {
            var transacao = new TransacaoPagamento(usuarioId, plano.Id, plano.Preco, numeroCartaoMock);

            if (PlanoAutorizaPagamento(plano))
            {
                transacao.Autorizar();

                var assinaturasAtivas = await _assinaturaRepository.ListarAssinaturasAtivas(usuarioId);
                foreach (var assinatura in assinaturasAtivas)
                    assinatura.Encerrar();

                await _assinaturaRepository.AdicionarAssinatura(new Assinatura(usuarioId, plano.Id));
            }
            else
            {
                transacao.Negar();
            }

            await _assinaturaRepository.AdicionarTransacao(transacao);
            return transacao;
        }

        private static bool PlanoAutorizaPagamento(PlanoAssinatura plano)
        {
            return plano.Nome.Equals("Individual", StringComparison.OrdinalIgnoreCase);
        }
    }
}
