using Streamer.Domain.Usuarios.Entities;
using Streamer.Domain.Usuarios.ValueObjects;

namespace Streamer.Domain.Usuarios.Factories
{
    public static class UsuarioFactory
    {
        public static Usuario CriarUsuario(string nome, string email, string senha)
        {
            return new Usuario(nome, new Email(email), senha);
        }
    }
}
