namespace Streamer.Application.Modelos
{
    public record CadastroUsuarioRequisicao(string Nome, string Email, string Senha);
    public record LoginRequisicao(string Email, string Senha);
    public record AssinarPlanoRequisicao(Guid UsuarioId, Guid PlanoAssinaturaId, string NumeroCartaoMock);
    public record CriarPlaylistRequisicao(Guid UsuarioId, string Nome);
    public record AtualizarPlaylistRequisicao(Guid UsuarioId, string Nome);
    public record AdicionarMusicaPlaylistRequisicao(Guid UsuarioId, Guid MusicaId);
}
