using Streamer.Domain.Favoritos.Entities;

namespace Streamer.Domain.Favoritos.Repositories
{
    public interface IFavoritoRepository
    {
        Task<IReadOnlyList<FavoritoMusica>> ListarMusicas(Guid usuarioId);
        Task<IReadOnlyList<FavoritoBanda>> ListarBandas(Guid usuarioId);
        Task<FavoritoMusica?> ObterMusica(Guid usuarioId, Guid musicaId);
        Task<FavoritoBanda?> ObterBanda(Guid usuarioId, Guid bandaId);
        Task AdicionarMusica(FavoritoMusica favorito);
        Task AdicionarBanda(FavoritoBanda favorito);
        Task RemoverMusica(FavoritoMusica favorito);
        Task RemoverBanda(FavoritoBanda favorito);
    }
}
