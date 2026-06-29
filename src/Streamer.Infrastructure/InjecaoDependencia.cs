using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Streamer.Application.Servicos;
using Streamer.Domain.Assinaturas.Repositories;
using Streamer.Domain.Assinaturas.Services;
using Streamer.Domain.Catalogo.Repositories;
using Streamer.Domain.Favoritos.Repositories;
using Streamer.Domain.Playlists.Repositories;
using Streamer.Domain.Usuarios.Repositories;
using Streamer.Infrastructure.Dados;
using Streamer.Infrastructure.Repositories;

namespace Streamer.Infrastructure
{
    public static class InjecaoDependencia
    {
        public static IServiceCollection AdicionarInfraestruturaStreamer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<StreamerDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ICatalogoRepository, CatalogoRepository>();
            services.AddScoped<IAssinaturaRepository, AssinaturaRepository>();
            services.AddScoped<IPlaylistRepository, PlaylistRepository>();
            services.AddScoped<IFavoritoRepository, FavoritoRepository>();

            services.AddScoped<ServicoDeAutorizacaoPagamento>();
            services.AddScoped<ContaAplicacaoServico>();
            services.AddScoped<CatalogoAplicacaoServico>();
            services.AddScoped<AssinaturaAplicacaoServico>();
            services.AddScoped<PlaylistAplicacaoServico>();
            services.AddScoped<FavoritoAplicacaoServico>();

            return services;
        }
    }
}
