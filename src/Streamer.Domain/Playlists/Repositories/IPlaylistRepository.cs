using Streamer.Domain.Playlists.Entities;

namespace Streamer.Domain.Playlists.Repositories
{
    public interface IPlaylistRepository
    {
        Task<IReadOnlyList<Playlist>> ListarPorUsuario(Guid usuarioId);
        Task<Playlist?> ObterPorId(Guid id);
        Task Adicionar(Playlist playlist);
        Task Atualizar(Playlist playlist);
        Task Remover(Playlist playlist);
    }
}
