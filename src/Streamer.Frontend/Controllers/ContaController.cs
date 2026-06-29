using Microsoft.AspNetCore.Mvc;
using Streamer.Frontend.Models;
using Streamer.Frontend.Services;

namespace Streamer.Frontend.Controllers;

public class ContaController : Controller
{
    private readonly StreamerApiClient _apiClient;

    public ContaController(StreamerApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public IActionResult Entrar(string? mensagem)
    {
        return View(new ContaViewModel
        {
            Email = "aluno@demo.com",
            Senha = "123456",
            Mensagem = mensagem
        });
    }

    [HttpPost]
    public async Task<IActionResult> Entrar(ContaViewModel model)
    {
        var resultado = await _apiClient.Entrar(new LoginRequisicao(model.Email, model.Senha));
        if (resultado?.Sucesso == true && resultado.Dados is not null)
        {
            HttpContext.Session.DefinirUsuario(resultado.Dados);
            if (await _apiClient.PossuiAssinaturaAtiva(resultado.Dados.Id))
                return RedirectToAction("Index", "Catalogo");

            return RedirectToAction("Index", "Assinaturas", new { mensagem = "Escolha um plano para continuar." });
        }

        model.Mensagem = resultado?.Mensagem ?? "Nao foi possivel entrar.";
        return View(model);
    }

    public IActionResult Cadastrar()
    {
        return View(new ContaViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(ContaViewModel model)
    {
        var resultado = await _apiClient.Cadastrar(new CadastroUsuarioRequisicao(model.Nome, model.Email, model.Senha));
        if (resultado?.Sucesso == true && resultado.Dados is not null)
        {
            HttpContext.Session.DefinirUsuario(resultado.Dados);
            return RedirectToAction("Index", "Assinaturas", new { mensagem = "Escolha um plano para continuar." });
        }

        model.Mensagem = resultado?.Mensagem ?? "Nao foi possivel cadastrar.";
        return View(model);
    }

    public IActionResult Sair()
    {
        HttpContext.Session.LimparUsuario();
        return RedirectToAction("Entrar", "Conta", new { mensagem = "Sessao encerrada." });
    }
}
