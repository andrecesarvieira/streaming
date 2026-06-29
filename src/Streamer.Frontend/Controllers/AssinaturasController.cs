using Microsoft.AspNetCore.Mvc;
using Streamer.Frontend.Models;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Controllers;

public class AssinaturasController : Controller
{
    private readonly StreamerApiClient _apiClient;

    public AssinaturasController(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? mensagem)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para contratar um plano." });

        return View(new AssinaturaViewModel
        {
            Usuario = usuario,
            Planos = await _apiClient.ListarPlanos(),
            AssinaturaAtual = await _apiClient.ObterAssinaturaAtiva(usuario.Id),
            Mensagem = mensagem
        });
    }

    [HttpPost]
    public async Task<IActionResult> Assinar(AssinaturaViewModel model)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para contratar um plano." });

        var resultado = await _apiClient.Assinar(new AssinarPlanoRequisicao(
            usuario.Id,
            model.PlanoAssinaturaId,
            model.NumeroCartaoMock));

        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }
}
