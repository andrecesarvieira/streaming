using Streamer.Domain.Assinaturas.Enums;
using Streamer.Domain.Assinaturas.ValueObjects;
using Streamer.Domain.Core;

namespace Streamer.Domain.Assinaturas.Entities
{
    public record TransacaoPagamento : Entity
    {
        public Guid UsuarioId { get; private set; }
        public Guid PlanoAssinaturaId { get; private set; }
        public ValorMonetario Valor { get; private set; } = new(0);
        public NumeroCartaoMock NumeroCartaoMock { get; private set; } = new("0000");
        public StatusPagamento Status { get; private set; } = StatusPagamento.Pendente;
        public DateTime CriadaEm { get; private set; } = DateTime.UtcNow;

        private TransacaoPagamento()
        {
        }

        public TransacaoPagamento(Guid usuarioId, Guid planoAssinaturaId, ValorMonetario valor, NumeroCartaoMock numeroCartaoMock)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("O usuario da transacao e obrigatorio.", nameof(usuarioId));
            if (planoAssinaturaId == Guid.Empty)
                throw new ArgumentException("O plano da transacao e obrigatorio.", nameof(planoAssinaturaId));

            UsuarioId = usuarioId;
            PlanoAssinaturaId = planoAssinaturaId;
            Valor = valor;
            NumeroCartaoMock = numeroCartaoMock;
        }

        public void Autorizar() => Status = StatusPagamento.Autorizado;

        public void Negar() => Status = StatusPagamento.Negado;
    }
}
