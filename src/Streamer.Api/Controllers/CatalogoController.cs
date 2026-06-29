using Microsoft.AspNetCore.Mvc;
using Streamer.Application.Servicos;

namespace Streamer.Api.Controllers
{
    [ApiController]
    [Route("api/catalogo")]
    public class CatalogoController : ControllerBase
    {
        private readonly CatalogoAplicacaoServico _catalogoAplicacaoServico;

        public CatalogoController(CatalogoAplicacaoServico catalogoAplicacaoServico)
        {
            _catalogoAplicacaoServico = catalogoAplicacaoServico;
        }

        [HttpGet]
        public async Task<IActionResult> ObterCatalogo()
        {
            return Ok(await _catalogoAplicacaoServico.ObterCatalogo());
        }
    }

    [ApiController]
    [Route("api/busca")]
    public class BuscaController : ControllerBase
    {
        private readonly CatalogoAplicacaoServico _catalogoAplicacaoServico;

        public BuscaController(CatalogoAplicacaoServico catalogoAplicacaoServico)
        {
            _catalogoAplicacaoServico = catalogoAplicacaoServico;
        }

        [HttpGet]
        public async Task<IActionResult> Buscar([FromQuery] string? termo)
        {
            return Ok(await _catalogoAplicacaoServico.Buscar(termo));
        }
    }
}
