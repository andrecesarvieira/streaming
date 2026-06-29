using System.Net.Http.Json;
using System.Text.Json;
using Streamer.Frontend.Models;

namespace Streamer.Frontend.Services;

public class StreamerApiClient
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public StreamerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CatalogoResumo> ObterCatalogo()
    {
        return await _httpClient.GetFromJsonAsync<CatalogoResumo>("/api/catalogo")
            ?? new CatalogoResumo([], [], [], []);
    }

    public async Task<BuscaResumo> Buscar(string termo)
    {
        return await _httpClient.GetFromJsonAsync<BuscaResumo>($"/api/busca?termo={Uri.EscapeDataString(termo)}")
            ?? new BuscaResumo([], []);
    }

    public async Task<IReadOnlyList<PlanoResumo>> ListarPlanos()
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<PlanoResumo>>("/api/assinaturas/planos")
            ?? [];
    }

    public async Task<bool> PossuiAssinaturaAtiva(Guid usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<bool>($"/api/assinaturas/ativa/{usuarioId}");
    }

    public async Task<AssinaturaResumo?> ObterAssinaturaAtiva(Guid usuarioId)
    {
        var resposta = await _httpClient.GetAsync($"/api/assinaturas/atual/{usuarioId}");
        if (!resposta.IsSuccessStatusCode)
            return null;

        return await LerJsonOuResultadoDeErro<AssinaturaResumo>(resposta);
    }

    public async Task<Resultado<UsuarioResumo>?> Cadastrar(CadastroUsuarioRequisicao requisicao)
    {
        var resposta = await _httpClient.PostAsJsonAsync("/api/contas/cadastrar", requisicao);
        return await LerJsonOuResultadoDeErro<Resultado<UsuarioResumo>>(resposta);
    }

    public async Task<Resultado<UsuarioResumo>?> Entrar(LoginRequisicao requisicao)
    {
        var resposta = await _httpClient.PostAsJsonAsync("/api/contas/entrar", requisicao);
        return await LerJsonOuResultadoDeErro<Resultado<UsuarioResumo>>(resposta);
    }

    public async Task<Resultado<TransacaoResumo>?> Assinar(AssinarPlanoRequisicao requisicao)
    {
        var resposta = await _httpClient.PostAsJsonAsync("/api/assinaturas/assinar", requisicao);
        return await LerJsonOuResultadoDeErro<Resultado<TransacaoResumo>>(resposta);
    }

    public async Task<IReadOnlyList<PlaylistResumo>> ListarPlaylists(Guid usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<PlaylistResumo>>($"/api/playlists/{usuarioId}")
            ?? [];
    }

    public async Task<Resultado<PlaylistResumo>?> CriarPlaylist(CriarPlaylistRequisicao requisicao)
    {
        var resposta = await _httpClient.PostAsJsonAsync("/api/playlists", requisicao);
        return await LerJsonOuResultadoDeErro<Resultado<PlaylistResumo>>(resposta);
    }

    public async Task<Resultado?> AtualizarPlaylist(Guid playlistId, AtualizarPlaylistRequisicao requisicao)
    {
        var resposta = await _httpClient.PutAsJsonAsync($"/api/playlists/{playlistId}", requisicao);
        return await LerResultado(resposta);
    }

    public async Task<Resultado?> ExcluirPlaylist(Guid playlistId, Guid usuarioId)
    {
        var resposta = await _httpClient.DeleteAsync($"/api/playlists/{playlistId}?usuarioId={usuarioId}");
        return await LerResultado(resposta);
    }

    public async Task<Resultado?> AdicionarMusica(Guid playlistId, AdicionarMusicaPlaylistRequisicao requisicao)
    {
        var resposta = await _httpClient.PostAsJsonAsync($"/api/playlists/{playlistId}/musicas", requisicao);
        return await LerResultado(resposta);
    }

    public async Task<Resultado?> RemoverMusica(Guid playlistId, Guid usuarioId, Guid musicaId)
    {
        var resposta = await _httpClient.DeleteAsync($"/api/playlists/{playlistId}/musicas/{musicaId}?usuarioId={usuarioId}");
        return await LerResultado(resposta);
    }

    public async Task<Resultado?> FavoritarMusica(Guid usuarioId, Guid musicaId)
    {
        var resposta = await _httpClient.PostAsync($"/api/favoritos/musicas/{musicaId}?usuarioId={usuarioId}", null);
        return await LerResultado(resposta);
    }

    public async Task<Resultado?> FavoritarBanda(Guid usuarioId, Guid bandaId)
    {
        var resposta = await _httpClient.PostAsync($"/api/favoritos/bandas/{bandaId}?usuarioId={usuarioId}", null);
        return await LerResultado(resposta);
    }

    public async Task<IReadOnlyList<FavoritoMusicaResumo>> ListarMusicasFavoritas(Guid usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<FavoritoMusicaResumo>>($"/api/favoritos/musicas/{usuarioId}")
            ?? [];
    }

    public async Task<IReadOnlyList<FavoritoBandaResumo>> ListarBandasFavoritas(Guid usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<FavoritoBandaResumo>>($"/api/favoritos/bandas/{usuarioId}")
            ?? [];
    }

    private static async Task<Resultado?> LerResultado(HttpResponseMessage resposta)
    {
        var texto = await resposta.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(texto))
            return new Resultado(resposta.IsSuccessStatusCode, resposta.IsSuccessStatusCode ? "Operacao realizada." : "A API nao retornou conteudo.");

        try
        {
            var resultado = JsonSerializer.Deserialize<Resultado>(texto, JsonOptions);
            if (resultado is not null)
                return resultado;
        }
        catch (JsonException)
        {
        }

        return new Resultado(resposta.IsSuccessStatusCode, NormalizarMensagem(texto));
    }

    private static async Task<T?> LerJsonOuResultadoDeErro<T>(HttpResponseMessage resposta)
    {
        var texto = await resposta.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(texto))
            return default;

        try
        {
            return JsonSerializer.Deserialize<T>(texto, JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static string NormalizarMensagem(string texto)
    {
        var mensagem = texto.Trim();
        return mensagem.Length <= 180 ? mensagem : "Nao foi possivel processar a resposta da API.";
    }
}
