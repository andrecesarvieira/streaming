using Streamer.Application.Modelos;
using Streamer.Domain.Assinaturas.Repositories;
using Streamer.Domain.Assinaturas.Services;
using Streamer.Domain.Assinaturas.ValueObjects;
using Streamer.Domain.Notificacoes.AntiCorruptionLayer;
using Streamer.Domain.Usuarios.Repositories;

namespace Streamer.Application.Servicos
{
    public class AssinaturaAplicacaoServico
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IAssinaturaRepository _assinaturaRepository;
        private readonly ServicoDeAutorizacaoPagamento _servicoDeAutorizacaoPagamento;

        public AssinaturaAplicacaoServico(
            IUsuarioRepository usuarioRepository,
            IAssinaturaRepository assinaturaRepository,
            ServicoDeAutorizacaoPagamento servicoDeAutorizacaoPagamento)
        {
            _usuarioRepository = usuarioRepository;
            _assinaturaRepository = assinaturaRepository;
            _servicoDeAutorizacaoPagamento = servicoDeAutorizacaoPagamento;
        }

        public async Task<IReadOnlyList<PlanoResumo>> ListarPlanos()
        {
            var planos = await _assinaturaRepository.ListarPlanos();
            return planos.Select(plano => new PlanoResumo(plano.Id, plano.Nome, plano.Preco.Valor, plano.Descricao)).ToList();
        }

        public async Task<bool> PossuiAssinaturaAtiva(Guid usuarioId)
        {
            var assinaturasAtivas = await _assinaturaRepository.ListarAssinaturasAtivas(usuarioId);
            return assinaturasAtivas.Any();
        }

        public async Task<AssinaturaResumo?> ObterAssinaturaAtiva(Guid usuarioId)
        {
            var assinatura = (await _assinaturaRepository.ListarAssinaturasAtivas(usuarioId))
                .OrderByDescending(item => item.IniciadaEm)
                .FirstOrDefault();

            if (assinatura is null)
                return null;

            var plano = await _assinaturaRepository.ObterPlanoPorId(assinatura.PlanoAssinaturaId);
            return new AssinaturaResumo(
                assinatura.Id,
                assinatura.UsuarioId,
                assinatura.PlanoAssinaturaId,
                plano?.Nome ?? "Plano nao encontrado",
                assinatura.Ativa,
                assinatura.IniciadaEm);
        }

        public async Task<Resultado<TransacaoResumo>> Assinar(AssinarPlanoRequisicao requisicao)
        {
            var usuario = await _usuarioRepository.ObterPorId(requisicao.UsuarioId);
            if (usuario is null)
                return new(false, "Usuario precisa estar cadastrado.", null);

            var plano = await _assinaturaRepository.ObterPlanoPorId(requisicao.PlanoAssinaturaId);
            if (plano is null)
                return new(false, "Plano nao encontrado.", null);

            var transacao = await _servicoDeAutorizacaoPagamento.AutorizarCompra(
                usuario.Id,
                plano,
                new NumeroCartaoMock(requisicao.NumeroCartaoMock));

            await _assinaturaRepository.Salvar();
            var notificacao = TransacaoPagamentoAdapter.AdaptarTransacao(transacao);

            return new(
                transacao.Status == Domain.Assinaturas.Enums.StatusPagamento.Autorizado,
                notificacao.Mensagem,
                new TransacaoResumo(
                    transacao.Id,
                    transacao.UsuarioId,
                    transacao.PlanoAssinaturaId,
                    transacao.Valor.Valor,
                    transacao.Status.ToString(),
                    transacao.CriadaEm));
        }
    }
}
