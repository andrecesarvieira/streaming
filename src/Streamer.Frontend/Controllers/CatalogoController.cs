using Microsoft.AspNetCore.Mvc;
using Streamer.Frontend.Models;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Controllers;

public class CatalogoController : Controller
{
    private readonly StreamerApiClient _apiClient;

    public CatalogoController(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? termo, string? mensagem)
    {
        var catalogo = await _apiClient.ObterCatalogo();
        var busca = string.IsNullOrWhiteSpace(termo) ? null : await _apiClient.Buscar(termo);
        var usuario = HttpContext.Session.ObterUsuario();
        IReadOnlyList<FavoritoMusicaResumo> musicasFavoritas =
            usuario is null ? [] : await _apiClient.ListarMusicasFavoritas(usuario.Id);
        IReadOnlyList<FavoritoBandaResumo> bandasFavoritas =
            usuario is null ? [] : await _apiClient.ListarBandasFavoritas(usuario.Id);

        return View(new CatalogoPaginaViewModel
        {
            Catalogo = catalogo,
            Busca = busca,
            Termo = termo,
            Usuario = usuario,
            Mensagem = mensagem,
            MusicasFavoritas = musicasFavoritas,
            BandasFavoritas = bandasFavoritas
        });
    }

    [HttpPost]
    public async Task<IActionResult> FavoritarMusica(Guid musicaId)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para favoritar musicas." });

        var resultado = await _apiClient.FavoritarMusica(usuario.Id, musicaId);
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }

    [HttpPost]
    public async Task<IActionResult> FavoritarBanda(Guid bandaId)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para favoritar bandas." });

        var resultado = await _apiClient.FavoritarBanda(usuario.Id, bandaId);
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }
}
