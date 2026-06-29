using Streamer.Application.Modelos;
using Streamer.Domain.Catalogo.Entities;
using Streamer.Domain.Catalogo.Repositories;
using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Repositories;

namespace Streamer.Application.Servicos
{
    public class CatalogoAplicacaoServico
    {
        private readonly ICatalogoRepository _catalogoRepository;
        private readonly IAssinaturaRepository _assinaturaRepository;

        public CatalogoAplicacaoServico(ICatalogoRepository catalogoRepository, IAssinaturaRepository assinaturaRepository)
        {
            _catalogoRepository = catalogoRepository;
            _assinaturaRepository = assinaturaRepository;
        }

        public async Task<CatalogoResumo> ObterCatalogo()
        {
            var bandas = await _catalogoRepository.ListarBandas();
            var albuns = await _catalogoRepository.ListarAlbuns();
            var musicas = await _catalogoRepository.ListarMusicas();
            var planos = await _assinaturaRepository.ListarPlanos();

            return new CatalogoResumo(
                bandas.Select(MapearBanda).ToList(),
                albuns.Select(MapearAlbum).ToList(),
                musicas.Select(MapearMusica).ToList(),
                planos.Select(MapearPlano).ToList());
        }

        public async Task<BuscaResumo> Buscar(string? termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
                return new([], []);

            var bandas = await _catalogoRepository.BuscarBandas(termo);
            var musicas = await _catalogoRepository.BuscarMusicas(termo);

            return new BuscaResumo(bandas.Select(MapearBanda).ToList(), musicas.Select(MapearMusica).ToList());
        }

        private static BandaResumo MapearBanda(Banda banda) => new(banda.Id, banda.Nome, banda.Descricao);
        private static AlbumResumo MapearAlbum(Album album) => new(album.Id, album.Titulo, album.AnoLancamento, album.BandaId);
        private static MusicaResumo MapearMusica(Musica musica) => new(musica.Id, musica.Titulo, musica.DuracaoEmSegundos, musica.BandaId, musica.AlbumId);
        private static PlanoResumo MapearPlano(PlanoAssinatura plano) => new(plano.Id, plano.Nome, plano.Preco.Valor, plano.Descricao);
    }
}
