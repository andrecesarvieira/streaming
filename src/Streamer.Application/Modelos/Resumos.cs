namespace Streamer.Application.Modelos
{
    public record UsuarioResumo(Guid Id, string Nome, string Email);
    public record BandaResumo(Guid Id, string Nome, string Descricao);
    public record AlbumResumo(Guid Id, string Titulo, int AnoLancamento, Guid BandaId);
    public record MusicaResumo(Guid Id, string Titulo, int DuracaoEmSegundos, Guid BandaId, Guid AlbumId);
    public record PlanoResumo(Guid Id, string Nome, decimal Preco, string Descricao);
    public record AssinaturaResumo(Guid Id, Guid UsuarioId, Guid PlanoAssinaturaId, string PlanoNome, bool Ativa, DateTime IniciadaEm);
    public record TransacaoResumo(Guid Id, Guid UsuarioId, Guid PlanoAssinaturaId, decimal Valor, string Status, DateTime CriadaEm);
    public record CatalogoResumo(IReadOnlyList<BandaResumo> Bandas, IReadOnlyList<AlbumResumo> Albuns, IReadOnlyList<MusicaResumo> Musicas, IReadOnlyList<PlanoResumo> Planos);
    public record BuscaResumo(IReadOnlyList<BandaResumo> Bandas, IReadOnlyList<MusicaResumo> Musicas);
}
