using Microsoft.AspNetCore.Mvc;
using Streamer.Application.Modelos;
using Streamer.Application.Servicos;

namespace Streamer.Api.Controllers
{
    [ApiController]
    [Route("api/playlists")]
    public class PlaylistsController : ControllerBase
    {
        private readonly PlaylistAplicacaoServico _playlistAplicacaoServico;

        public PlaylistsController(PlaylistAplicacaoServico playlistAplicacaoServico)
        {
            _playlistAplicacaoServico = playlistAplicacaoServico;
        }

        [HttpGet("{usuarioId:guid}")]
        public async Task<IActionResult> Listar(Guid usuarioId)
        {
            return Ok(await _playlistAplicacaoServico.Listar(usuarioId));
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CriarPlaylistRequisicao requisicao)
        {
            var resultado = await _playlistAplicacaoServico.Criar(requisicao);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPut("{playlistId:guid}")]
        public async Task<IActionResult> Atualizar(Guid playlistId, AtualizarPlaylistRequisicao requisicao)
        {
            var resultado = await _playlistAplicacaoServico.Atualizar(playlistId, requisicao);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("{playlistId:guid}")]
        public async Task<IActionResult> Excluir(Guid playlistId, [FromQuery] Guid usuarioId)
        {
            var resultado = await _playlistAplicacaoServico.Excluir(playlistId, usuarioId);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("{playlistId:guid}/musicas")]
        public async Task<IActionResult> AdicionarMusica(Guid playlistId, AdicionarMusicaPlaylistRequisicao requisicao)
        {
            var resultado = await _playlistAplicacaoServico.AdicionarMusica(playlistId, requisicao);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("{playlistId:guid}/musicas/{musicaId:guid}")]
        public async Task<IActionResult> RemoverMusica(Guid playlistId, Guid musicaId, [FromQuery] Guid usuarioId)
        {
            var resultado = await _playlistAplicacaoServico.RemoverMusica(
                playlistId,
                new AdicionarMusicaPlaylistRequisicao(usuarioId, musicaId));

            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
