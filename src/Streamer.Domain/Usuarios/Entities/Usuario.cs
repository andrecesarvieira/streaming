using Streamer.Domain.Core;
using Streamer.Domain.Usuarios.ValueObjects;

namespace Streamer.Domain.Usuarios.Entities
{
    public record Usuario : Entity
    {
        public string Nome { get; private set; } = string.Empty;
        public Email Email { get; private set; } = new("usuario@exemplo.com");
        public string Senha { get; private set; } = string.Empty;
        public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;

        private Usuario()
        {
        }

        public Usuario(string nome, Email email, string senha)
        {
            Validar(nome, senha);

            Nome = nome.Trim();
            Email = email;
            Senha = senha;
        }

        private static void Validar(string nome, string senha)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do usuario e obrigatorio.", nameof(nome));
            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("A senha do usuario e obrigatoria.", nameof(senha));
        }

        public bool SenhaConfere(string senha) => Senha == senha;
    }
}
