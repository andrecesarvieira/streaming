using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Repositories;
using Streamer.Infrastructure.Dados;

namespace Streamer.Infrastructure.Repositories
{
    public class AssinaturaRepository : IAssinaturaRepository
    {
        private readonly StreamerDbContext _dbContext;

        public AssinaturaRepository(StreamerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<PlanoAssinatura>> ListarPlanos() =>
            await _dbContext.PlanosAssinatura.AsNoTracking().ToListAsync();

        public Task<PlanoAssinatura?> ObterPlanoPorId(Guid id) =>
            _dbContext.PlanosAssinatura.FirstOrDefaultAsync(plano => plano.Id == id);

        public async Task<IReadOnlyList<Assinatura>> ListarAssinaturasAtivas(Guid usuarioId) =>
            await _dbContext.Assinaturas
                .Where(assinatura => assinatura.UsuarioId == usuarioId && assinatura.Ativa)
                .ToListAsync();

        public async Task<IReadOnlyList<TransacaoPagamento>> ListarTransacoes(Guid usuarioId) =>
            await _dbContext.TransacoesPagamento.AsNoTracking()
                .Where(transacao => transacao.UsuarioId == usuarioId)
                .ToListAsync();

        public async Task AdicionarAssinatura(Assinatura assinatura) => await _dbContext.Assinaturas.AddAsync(assinatura);

        public async Task AdicionarTransacao(TransacaoPagamento transacao) => await _dbContext.TransacoesPagamento.AddAsync(transacao);

        public Task Salvar() => _dbContext.SaveChangesAsync();
    }
}
