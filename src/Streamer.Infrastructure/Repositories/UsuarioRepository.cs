using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Usuarios.Entities;
using Streamer.Domain.Usuarios.Repositories;
using Streamer.Domain.Usuarios.ValueObjects;
using Streamer.Infrastructure.Dados;

namespace Streamer.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly StreamerDbContext _dbContext;

        public UsuarioRepository(StreamerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Usuario?> ObterPorId(Guid id) => _dbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id);

        public Task<Usuario?> ObterPorEmail(Email email) =>
            _dbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email.Valor == email.Valor);

        public async Task Adicionar(Usuario usuario)
        {
            await _dbContext.Usuarios.AddAsync(usuario);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Atualizar(Usuario usuario)
        {
            _dbContext.Usuarios.Update(usuario);
            await _dbContext.SaveChangesAsync();
        }
    }
}
