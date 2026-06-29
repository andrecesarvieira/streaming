using Microsoft.EntityFrameworkCore;

namespace Streamer.Infrastructure.Dados
{
    public static class InicializadorBanco
    {
        public static async Task AplicarMigrations(StreamerDbContext dbContext)
        {
            await dbContext.Database.MigrateAsync();
        }
    }
}
