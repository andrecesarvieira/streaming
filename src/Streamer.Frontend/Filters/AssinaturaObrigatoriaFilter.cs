using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Filters;

public class AssinaturaObrigatoriaFilter : IAsyncActionFilter
{
    private readonly StreamerApiClient _apiClient;

    public AssinaturaObrigatoriaFilter(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var controller = context.RouteData.Values["controller"]?.ToString();

        if (RotaLivre(controller))
        {
            await next();
            return;
        }

        var usuario = context.HttpContext.Session.ObterUsuario();
        if (usuario is null)
        {
            context.Result = new RedirectToActionResult("Entrar", "Conta", new { mensagem = "Entre para continuar." });
            return;
        }

        if (!await _apiClient.PossuiAssinaturaAtiva(usuario.Id))
        {
            context.Result = new RedirectToActionResult("Index", "Assinaturas", new { mensagem = "Assine um plano para acessar o sistema." });
            return;
        }

        await next();
    }

    private static bool RotaLivre(string? controller)
    {
        return controller is "Conta" or "Assinaturas";
    }
}
