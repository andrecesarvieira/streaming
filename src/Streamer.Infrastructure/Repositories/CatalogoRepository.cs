using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Catalogo.Entities;
using Streamer.Domain.Catalogo.Repositories;
using Streamer.Infrastructure.Dados;

namespace Streamer.Infrastructure.Repositories
{
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly StreamerDbContext _dbContext;

        public CatalogoRepository(StreamerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<Banda>> ListarBandas() => await _dbContext.Bandas.AsNoTracking().ToListAsync();
        public async Task<IReadOnlyList<Album>> ListarAlbuns() => await _dbContext.Albuns.AsNoTracking().ToListAsync();
        public async Task<IReadOnlyList<Musica>> ListarMusicas() => await _dbContext.Musicas.AsNoTracking().ToListAsync();
        public Task<Musica?> ObterMusicaPorId(Guid id) => _dbContext.Musicas.FirstOrDefaultAsync(musica => musica.Id == id);
        public Task<Banda?> ObterBandaPorId(Guid id) => _dbContext.Bandas.FirstOrDefaultAsync(banda => banda.Id == id);

        public async Task<IReadOnlyList<Banda>> BuscarBandas(string termo)
        {
            var texto = termo.Trim().ToLowerInvariant();
            return await _dbContext.Bandas.AsNoTracking()
                .Where(banda => banda.Nome.ToLower().Contains(texto))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Musica>> BuscarMusicas(string termo)
        {
            var texto = termo.Trim().ToLowerInvariant();
            return await _dbContext.Musicas.AsNoTracking()
                .Where(musica => musica.Titulo.ToLower().Contains(texto))
                .ToListAsync();
        }
    }
}
