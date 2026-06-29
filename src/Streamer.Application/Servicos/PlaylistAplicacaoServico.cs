using Streamer.Application.Modelos;
using Streamer.Domain.Catalogo.Repositories;
using Streamer.Domain.Playlists.Entities;
using Streamer.Domain.Playlists.Repositories;

namespace Streamer.Application.Servicos
{
    public class PlaylistAplicacaoServico
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly ICatalogoRepository _catalogoRepository;

        public PlaylistAplicacaoServico(IPlaylistRepository playlistRepository, ICatalogoRepository catalogoRepository)
        {
            _playlistRepository = playlistRepository;
            _catalogoRepository = catalogoRepository;
        }

        public Task<IReadOnlyList<Playlist>> Listar(Guid usuarioId) => _playlistRepository.ListarPorUsuario(usuarioId);

        public async Task<Resultado<Playlist>> Criar(CriarPlaylistRequisicao requisicao)
        {
            var playlist = new Playlist(requisicao.Nome, requisicao.UsuarioId);
            await _playlistRepository.Adicionar(playlist);
            return new(true, "Playlist criada.", playlist);
        }

        public async Task<Resultado> Atualizar(Guid playlistId, AtualizarPlaylistRequisicao requisicao)
        {
            var playlist = await _playlistRepository.ObterPorId(playlistId);
            if (playlist is null || playlist.UsuarioId != requisicao.UsuarioId)
                return new(false, "Playlist nao encontrada.");

            playlist.Renomear(requisicao.Nome);
            await _playlistRepository.Atualizar(playlist);
            return new(true, "Playlist atualizada.");
        }

        public async Task<Resultado> Excluir(Guid playlistId, Guid usuarioId)
        {
            var playlist = await _playlistRepository.ObterPorId(playlistId);
            if (playlist is null || playlist.UsuarioId != usuarioId)
                return new(false, "Playlist nao encontrada.");

            await _playlistRepository.Remover(playlist);
            return new(true, "Playlist excluida.");
        }

        public async Task<Resultado> AdicionarMusica(Guid playlistId, AdicionarMusicaPlaylistRequisicao requisicao)
        {
            var playlist = await _playlistRepository.ObterPorId(playlistId);
            if (playlist is null || playlist.UsuarioId != requisicao.UsuarioId)
                return new(false, "Playlist nao encontrada.");

            var musica = await _catalogoRepository.ObterMusicaPorId(requisicao.MusicaId);
            if (musica is null)
                return new(false, "Musica nao encontrada.");

            playlist.AdicionarMusica(musica.Id);
            await _playlistRepository.Atualizar(playlist);
            return new(true, "Musica adicionada.");
        }

        public async Task<Resultado> RemoverMusica(Guid playlistId, AdicionarMusicaPlaylistRequisicao requisicao)
        {
            var playlist = await _playlistRepository.ObterPorId(playlistId);
            if (playlist is null || playlist.UsuarioId != requisicao.UsuarioId)
                return new(false, "Playlist nao encontrada.");

            playlist.RemoverMusica(requisicao.MusicaId);
            await _playlistRepository.Atualizar(playlist);
            return new(true, "Musica removida.");
        }
    }
}
