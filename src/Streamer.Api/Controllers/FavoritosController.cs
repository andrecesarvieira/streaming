using Microsoft.AspNetCore.Mvc;
using Streamer.Application.Servicos;

namespace Streamer.Api.Controllers
{
    [ApiController]
    [Route("api/favoritos")]
    public class FavoritosController : ControllerBase
    {
        private readonly FavoritoAplicacaoServico _favoritoAplicacaoServico;

        public FavoritosController(FavoritoAplicacaoServico favoritoAplicacaoServico)
        {
            _favoritoAplicacaoServico = favoritoAplicacaoServico;
        }

        [HttpGet("musicas/{usuarioId:guid}")]
        public async Task<IActionResult> ListarMusicas(Guid usuarioId)
        {
            return Ok(await _favoritoAplicacaoServico.ListarMusicas(usuarioId));
        }

        [HttpPost("musicas/{musicaId:guid}")]
        public async Task<IActionResult> FavoritarMusica(Guid musicaId, [FromQuery] Guid usuarioId)
        {
            var resultado = await _favoritoAplicacaoServico.FavoritarMusica(usuarioId, musicaId);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("bandas/{usuarioId:guid}")]
        public async Task<IActionResult> ListarBandas(Guid usuarioId)
        {
            return Ok(await _favoritoAplicacaoServico.ListarBandas(usuarioId));
        }

        [HttpPost("bandas/{bandaId:guid}")]
        public async Task<IActionResult> FavoritarBanda(Guid bandaId, [FromQuery] Guid usuarioId)
        {
            var resultado = await _favoritoAplicacaoServico.FavoritarBanda(usuarioId, bandaId);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
