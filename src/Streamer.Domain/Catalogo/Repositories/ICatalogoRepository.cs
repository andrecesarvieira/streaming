using Streamer.Domain.Catalogo.Entities;

namespace Streamer.Domain.Catalogo.Repositories
{
    public interface ICatalogoRepository
    {
        Task<IReadOnlyList<Banda>> ListarBandas();
        Task<IReadOnlyList<Album>> ListarAlbuns();
        Task<IReadOnlyList<Musica>> ListarMusicas();
        Task<Musica?> ObterMusicaPorId(Guid id);
        Task<Banda?> ObterBandaPorId(Guid id);
        Task<IReadOnlyList<Banda>> BuscarBandas(string termo);
        Task<IReadOnlyList<Musica>> BuscarMusicas(string termo);
    }
}
