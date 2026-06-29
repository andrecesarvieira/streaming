using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Favoritos.Entities;
using Streamer.Domain.Favoritos.Repositories;
using Streamer.Infrastructure.Dados;

namespace Streamer.Infrastructure.Repositories
{
    public class FavoritoRepository : IFavoritoRepository
    {
        private readonly StreamerDbContext _dbContext;

        public FavoritoRepository(StreamerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<FavoritoMusica>> ListarMusicas(Guid usuarioId) =>
            await _dbContext.FavoritosMusica.AsNoTracking()
                .Where(favorito => favorito.UsuarioId == usuarioId)
                .ToListAsync();

        public async Task<IReadOnlyList<FavoritoBanda>> ListarBandas(Guid usuarioId) =>
            await _dbContext.FavoritosBanda.AsNoTracking()
                .Where(favorito => favorito.UsuarioId == usuarioId)
                .ToListAsync();

        public Task<FavoritoMusica?> ObterMusica(Guid usuarioId, Guid musicaId) =>
            _dbContext.FavoritosMusica.FirstOrDefaultAsync(item =>
                item.UsuarioId == usuarioId && item.MusicaId == musicaId);

        public Task<FavoritoBanda?> ObterBanda(Guid usuarioId, Guid bandaId) =>
            _dbContext.FavoritosBanda.FirstOrDefaultAsync(item =>
                item.UsuarioId == usuarioId && item.BandaId == bandaId);

        public async Task AdicionarMusica(FavoritoMusica favorito)
        {
            var existe = await _dbContext.FavoritosMusica.AnyAsync(item =>
                item.UsuarioId == favorito.UsuarioId && item.MusicaId == favorito.MusicaId);
            if (!existe)
            {
                await _dbContext.FavoritosMusica.AddAsync(favorito);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task AdicionarBanda(FavoritoBanda favorito)
        {
            var existe = await _dbContext.FavoritosBanda.AnyAsync(item =>
                item.UsuarioId == favorito.UsuarioId && item.BandaId == favorito.BandaId);
            if (!existe)
            {
                await _dbContext.FavoritosBanda.AddAsync(favorito);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task RemoverMusica(FavoritoMusica favorito)
        {
            _dbContext.FavoritosMusica.Remove(favorito);
            await _dbContext.SaveChangesAsync();
        }

        public async Task RemoverBanda(FavoritoBanda favorito)
        {
            _dbContext.FavoritosBanda.Remove(favorito);
            await _dbContext.SaveChangesAsync();
        }
    }
}
