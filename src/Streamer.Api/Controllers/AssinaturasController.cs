using Microsoft.AspNetCore.Mvc;
using Streamer.Application.Modelos;
using Streamer.Application.Servicos;

namespace Streamer.Api.Controllers
{
    [ApiController]
    [Route("api/assinaturas")]
    public class AssinaturasController : ControllerBase
    {
        private readonly AssinaturaAplicacaoServico _assinaturaAplicacaoServico;

        public AssinaturasController(AssinaturaAplicacaoServico assinaturaAplicacaoServico)
        {
            _assinaturaAplicacaoServico = assinaturaAplicacaoServico;
        }

        [HttpGet("planos")]
        public async Task<IActionResult> ListarPlanos()
        {
            return Ok(await _assinaturaAplicacaoServico.ListarPlanos());
        }

        [HttpGet("ativa/{usuarioId:guid}")]
        public async Task<IActionResult> PossuiAssinaturaAtiva(Guid usuarioId)
        {
            return Ok(await _assinaturaAplicacaoServico.PossuiAssinaturaAtiva(usuarioId));
        }

        [HttpGet("atual/{usuarioId:guid}")]
        public async Task<IActionResult> ObterAssinaturaAtiva(Guid usuarioId)
        {
            var assinatura = await _assinaturaAplicacaoServico.ObterAssinaturaAtiva(usuarioId);
            return assinatura is null ? NotFound() : Ok(assinatura);
        }

        [HttpPost("assinar")]
        public async Task<IActionResult> Assinar(AssinarPlanoRequisicao requisicao)
        {
            var resultado = await _assinaturaAplicacaoServico.Assinar(requisicao);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
