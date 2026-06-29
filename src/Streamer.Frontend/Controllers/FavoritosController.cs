using Microsoft.AspNetCore.Mvc;
using Streamer.Frontend.Models;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Controllers;

public class FavoritosController : Controller
{
    private readonly StreamerApiClient _apiClient;

    public FavoritosController(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? mensagem)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para ver seus favoritos." });

        return View(new FavoritosViewModel
        {
            Usuario = usuario,
            Catalogo = await _apiClient.ObterCatalogo(),
            MusicasFavoritas = await _apiClient.ListarMusicasFavoritas(usuario.Id),
            BandasFavoritas = await _apiClient.ListarBandasFavoritas(usuario.Id),
            Mensagem = mensagem
        });
    }
}
