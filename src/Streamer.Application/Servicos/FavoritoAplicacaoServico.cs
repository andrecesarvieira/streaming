using Streamer.Application.Modelos;
using Streamer.Domain.Catalogo.Repositories;
using Streamer.Domain.Favoritos.Entities;
using Streamer.Domain.Favoritos.Repositories;

namespace Streamer.Application.Servicos
{
    public class FavoritoAplicacaoServico
    {
        private readonly IFavoritoRepository _favoritoRepository;
        private readonly ICatalogoRepository _catalogoRepository;

        public FavoritoAplicacaoServico(IFavoritoRepository favoritoRepository, ICatalogoRepository catalogoRepository)
        {
            _favoritoRepository = favoritoRepository;
            _catalogoRepository = catalogoRepository;
        }

        public Task<IReadOnlyList<FavoritoMusica>> ListarMusicas(Guid usuarioId) => _favoritoRepository.ListarMusicas(usuarioId);
        public Task<IReadOnlyList<FavoritoBanda>> ListarBandas(Guid usuarioId) => _favoritoRepository.ListarBandas(usuarioId);

        public async Task<Resultado> FavoritarMusica(Guid usuarioId, Guid musicaId)
        {
            if (await _catalogoRepository.ObterMusicaPorId(musicaId) is null)
                return new(false, "Musica nao encontrada.");

            var favoritoExistente = await _favoritoRepository.ObterMusica(usuarioId, musicaId);
            if (favoritoExistente is not null)
            {
                await _favoritoRepository.RemoverMusica(favoritoExistente);
                return new(true, "Musica removida dos favoritos.");
            }

            await _favoritoRepository.AdicionarMusica(new FavoritoMusica(usuarioId, musicaId));
            return new(true, "Musica favoritada.");
        }

        public async Task<Resultado> FavoritarBanda(Guid usuarioId, Guid bandaId)
        {
            if (await _catalogoRepository.ObterBandaPorId(bandaId) is null)
                return new(false, "Banda nao encontrada.");

            var favoritoExistente = await _favoritoRepository.ObterBanda(usuarioId, bandaId);
            if (favoritoExistente is not null)
            {
                await _favoritoRepository.RemoverBanda(favoritoExistente);
                return new(true, "Banda removida dos favoritos.");
            }

            await _favoritoRepository.AdicionarBanda(new FavoritoBanda(usuarioId, bandaId));
            return new(true, "Banda favoritada.");
        }
    }
}
