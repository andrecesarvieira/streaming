using Streamer.Domain.Core;

namespace Streamer.Domain.Assinaturas.Entities
{
    public record Assinatura : Entity
    {
        public Guid UsuarioId { get; private set; }
        public Guid PlanoAssinaturaId { get; private set; }
        public bool Ativa { get; private set; }
        public DateTime IniciadaEm { get; private set; } = DateTime.UtcNow;
        public DateTime? EncerradaEm { get; private set; }

        private Assinatura()
        {
        }

        public Assinatura(Guid usuarioId, Guid planoAssinaturaId)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("O usuario da assinatura e obrigatorio.", nameof(usuarioId));
            if (planoAssinaturaId == Guid.Empty)
                throw new ArgumentException("O plano da assinatura e obrigatorio.", nameof(planoAssinaturaId));

            UsuarioId = usuarioId;
            PlanoAssinaturaId = planoAssinaturaId;
            Ativa = true;
        }

        public void Encerrar()
        {
            Ativa = false;
            EncerradaEm = DateTime.UtcNow;
        }
    }
}
