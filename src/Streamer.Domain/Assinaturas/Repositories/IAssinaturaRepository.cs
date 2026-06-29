using Streamer.Domain.Assinaturas.Entities;

namespace Streamer.Domain.Assinaturas.Repositories
{
    public interface IAssinaturaRepository
    {
        Task<IReadOnlyList<PlanoAssinatura>> ListarPlanos();
        Task<PlanoAssinatura?> ObterPlanoPorId(Guid id);
        Task<IReadOnlyList<Assinatura>> ListarAssinaturasAtivas(Guid usuarioId);
        Task<IReadOnlyList<TransacaoPagamento>> ListarTransacoes(Guid usuarioId);
        Task AdicionarAssinatura(Assinatura assinatura);
        Task AdicionarTransacao(TransacaoPagamento transacao);
        Task Salvar();
    }
}
