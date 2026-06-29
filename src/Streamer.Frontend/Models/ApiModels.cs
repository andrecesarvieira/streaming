using System.Text.Json.Serialization;

namespace Streamer.Frontend.Models;

public record Resultado<T>(bool Sucesso, string Mensagem, T? Dados);
public record Resultado(bool Sucesso, string Mensagem);

public record UsuarioResumo(Guid Id, string Nome, string Email);
public record BandaResumo(Guid Id, string Nome, string Descricao);
public record AlbumResumo(Guid Id, string Titulo, int AnoLancamento, Guid BandaId);
public record MusicaResumo(Guid Id, string Titulo, int DuracaoEmSegundos, Guid BandaId, Guid AlbumId);
public record PlanoResumo(Guid Id, string Nome, decimal Preco, string Descricao);
public record AssinaturaResumo(Guid Id, Guid UsuarioId, Guid PlanoAssinaturaId, string PlanoNome, bool Ativa, DateTime IniciadaEm);
public record TransacaoResumo(Guid Id, Guid UsuarioId, Guid PlanoAssinaturaId, decimal Valor, string Status, DateTime CriadaEm);
public record CatalogoResumo(IReadOnlyList<BandaResumo> Bandas, IReadOnlyList<AlbumResumo> Albuns, IReadOnlyList<MusicaResumo> Musicas, IReadOnlyList<PlanoResumo> Planos);
public record BuscaResumo(IReadOnlyList<BandaResumo> Bandas, IReadOnlyList<MusicaResumo> Musicas);
public record FavoritoMusicaResumo(Guid Id, Guid UsuarioId, Guid MusicaId);
public record FavoritoBandaResumo(Guid Id, Guid UsuarioId, Guid BandaId);

public record CadastroUsuarioRequisicao(string Nome, string Email, string Senha);
public record LoginRequisicao(string Email, string Senha);
public record AssinarPlanoRequisicao(Guid UsuarioId, Guid PlanoAssinaturaId, string NumeroCartaoMock);
public record CriarPlaylistRequisicao(Guid UsuarioId, string Nome);
public record AtualizarPlaylistRequisicao(Guid UsuarioId, string Nome);
public record AdicionarMusicaPlaylistRequisicao(Guid UsuarioId, Guid MusicaId);

public class CatalogoPaginaViewModel
{
    public CatalogoResumo Catalogo { get; set; } = new([], [], [], []);
    public BuscaResumo? Busca { get; set; }
    public string? Termo { get; set; }
    public UsuarioResumo? Usuario { get; set; }
    public string? Mensagem { get; set; }
    public IReadOnlyList<FavoritoMusicaResumo> MusicasFavoritas { get; set; } = [];
    public IReadOnlyList<FavoritoBandaResumo> BandasFavoritas { get; set; } = [];

    public bool MusicaEstaFavoritada(Guid musicaId) => MusicasFavoritas.Any(favorito => favorito.MusicaId == musicaId);
    public bool BandaEstaFavoritada(Guid bandaId) => BandasFavoritas.Any(favorito => favorito.BandaId == bandaId);
}

public class ContaViewModel
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string? Mensagem { get; set; }
}

public class AssinaturaViewModel
{
    public IReadOnlyList<PlanoResumo> Planos { get; set; } = [];
    public AssinaturaResumo? AssinaturaAtual { get; set; }
    public Guid PlanoAssinaturaId { get; set; }
    public string NumeroCartaoMock { get; set; } = "2222";
    public UsuarioResumo? Usuario { get; set; }
    public string? Mensagem { get; set; }

    public bool PlanoEstaContratado(Guid planoId) => AssinaturaAtual?.PlanoAssinaturaId == planoId && AssinaturaAtual.Ativa;
}

public class PlaylistViewModel
{
    public string Nome { get; set; } = string.Empty;
    public IReadOnlyList<PlaylistResumo> Playlists { get; set; } = [];
    public CatalogoResumo Catalogo { get; set; } = new([], [], [], []);
    public UsuarioResumo? Usuario { get; set; }
    public string? Mensagem { get; set; }
}

public record PlaylistResumo(Guid Id, string Nome, Guid UsuarioId, DateTime CriadaEm, IReadOnlyList<Guid> MusicasIds);

public class FavoritosViewModel
{
    public UsuarioResumo? Usuario { get; set; }
    public CatalogoResumo Catalogo { get; set; } = new([], [], [], []);
    public IReadOnlyList<FavoritoMusicaResumo> MusicasFavoritas { get; set; } = [];
    public IReadOnlyList<FavoritoBandaResumo> BandasFavoritas { get; set; } = [];
    public string? Mensagem { get; set; }

    public IEnumerable<MusicaResumo> Musicas()
    {
        var ids = MusicasFavoritas.Select(favorito => favorito.MusicaId).ToHashSet();
        return Catalogo.Musicas.Where(musica => ids.Contains(musica.Id));
    }

    public IEnumerable<BandaResumo> Bandas()
    {
        var ids = BandasFavoritas.Select(favorito => favorito.BandaId).ToHashSet();
        return Catalogo.Bandas.Where(banda => ids.Contains(banda.Id));
    }
}
