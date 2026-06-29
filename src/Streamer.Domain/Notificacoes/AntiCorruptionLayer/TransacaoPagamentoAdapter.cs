using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Enums;
using Streamer.Domain.Notificacoes.DTOs;

namespace Streamer.Domain.Notificacoes.AntiCorruptionLayer
{
    public static class TransacaoPagamentoAdapter
    {
        public static NotificacaoPagamentoDTO AdaptarTransacao(TransacaoPagamento transacao)
        {
            var mensagem = transacao.Status == StatusPagamento.Autorizado
                ? "Sua assinatura foi ativada com sucesso."
                : "Nao foi possivel autorizar o pagamento.";

            return new NotificacaoPagamentoDTO(transacao.UsuarioId, mensagem);
        }
    }
}
