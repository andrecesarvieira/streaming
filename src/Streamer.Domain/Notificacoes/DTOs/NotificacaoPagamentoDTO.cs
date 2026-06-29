namespace Streamer.Domain.Notificacoes.DTOs
{
    public class NotificacaoPagamentoDTO
    {
        public Guid UsuarioId { get; private set; }
        public string Mensagem { get; private set; } = string.Empty;

        public NotificacaoPagamentoDTO(Guid usuarioId, string mensagem)
        {
            UsuarioId = usuarioId;
            Mensagem = mensagem;
        }
    }
}
