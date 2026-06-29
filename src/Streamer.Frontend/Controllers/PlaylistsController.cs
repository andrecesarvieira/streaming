using Microsoft.AspNetCore.Mvc;
using Streamer.Frontend.Models;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Controllers;

public class PlaylistsController : Controller
{
    private readonly StreamerApiClient _apiClient;

    public PlaylistsController(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? mensagem)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta", new { mensagem = "Entre para criar playlists." });

        return View(new PlaylistViewModel
        {
            Usuario = usuario,
            Playlists = await _apiClient.ListarPlaylists(usuario.Id),
            Catalogo = await _apiClient.ObterCatalogo(),
            Mensagem = mensagem
        });
    }

    [HttpPost]
    public async Task<IActionResult> Criar(PlaylistViewModel model)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta");

        var resultado = await _apiClient.CriarPlaylist(new CriarPlaylistRequisicao(usuario.Id, model.Nome));
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }

    [HttpPost]
    public async Task<IActionResult> Editar(Guid playlistId, string nome)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta");

        var resultado = await _apiClient.AtualizarPlaylist(playlistId, new AtualizarPlaylistRequisicao(usuario.Id, nome));
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(Guid playlistId)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta");

        var resultado = await _apiClient.ExcluirPlaylist(playlistId, usuario.Id);
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarMusica(Guid playlistId, Guid musicaId)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta");

        var resultado = await _apiClient.AdicionarMusica(
            playlistId,
            new AdicionarMusicaPlaylistRequisicao(usuario.Id, musicaId));

        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }

    [HttpPost]
    public async Task<IActionResult> RemoverMusica(Guid playlistId, Guid musicaId)
    {
        var usuario = HttpContext.Session.ObterUsuario();
        if (usuario is null)
            return RedirectToAction("Entrar", "Conta");

        var resultado = await _apiClient.RemoverMusica(playlistId, usuario.Id, musicaId);
        return RedirectToAction(nameof(Index), new { mensagem = resultado?.Mensagem });
    }
}
