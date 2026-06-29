using Streamer.Domain.Usuarios.Entities;
using Streamer.Domain.Usuarios.ValueObjects;

namespace Streamer.Domain.Usuarios.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorId(Guid id);
        Task<Usuario?> ObterPorEmail(Email email);
        Task Adicionar(Usuario usuario);
        Task Atualizar(Usuario usuario);
    }
}
