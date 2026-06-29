using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Playlists.Entities;
using Streamer.Domain.Playlists.Repositories;
using Streamer.Infrastructure.Dados;

namespace Streamer.Infrastructure.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly StreamerDbContext _dbContext;

        public PlaylistRepository(StreamerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<Playlist>> ListarPorUsuario(Guid usuarioId) =>
            await _dbContext.Playlists.AsNoTracking()
                .Where(playlist => playlist.UsuarioId == usuarioId)
                .ToListAsync();

        public Task<Playlist?> ObterPorId(Guid id) =>
            _dbContext.Playlists.FirstOrDefaultAsync(playlist => playlist.Id == id);

        public async Task Adicionar(Playlist playlist)
        {
            await _dbContext.Playlists.AddAsync(playlist);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Atualizar(Playlist playlist)
        {
            _dbContext.Playlists.Update(playlist);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Remover(Playlist playlist)
        {
            _dbContext.Playlists.Remove(playlist);
            await _dbContext.SaveChangesAsync();
        }
    }
}
