using Microsoft.AspNetCore.Mvc;
using Streamer.Application.Modelos;
using Streamer.Application.Servicos;

namespace Streamer.Api.Controllers
{
    [ApiController]
    [Route("api/contas")]
    public class ContasController : ControllerBase
    {
        private readonly ContaAplicacaoServico _contaAplicacaoServico;

        public ContasController(ContaAplicacaoServico contaAplicacaoServico)
        {
            _contaAplicacaoServico = contaAplicacaoServico;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar(CadastroUsuarioRequisicao requisicao)
        {
            var resultado = await _contaAplicacaoServico.Cadastrar(requisicao);
            return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("entrar")]
        public async Task<IActionResult> Entrar(LoginRequisicao requisicao)
        {
            var resultado = await _contaAplicacaoServico.Entrar(requisicao);
            return resultado.Sucesso ? Ok(resultado) : Unauthorized(resultado);
        }
    }
}
