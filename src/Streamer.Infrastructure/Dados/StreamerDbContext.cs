using Microsoft.EntityFrameworkCore;
using Streamer.Domain.Assinaturas.Entities;
using Streamer.Domain.Assinaturas.Enums;
using Streamer.Domain.Catalogo.Entities;
using Streamer.Domain.Favoritos.Entities;
using Streamer.Domain.Playlists.Entities;
using Streamer.Domain.Usuarios.Entities;

namespace Streamer.Infrastructure.Dados
{
    public class StreamerDbContext : DbContext
    {
        public StreamerDbContext(DbContextOptions<StreamerDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Banda> Bandas => Set<Banda>();
        public DbSet<Album> Albuns => Set<Album>();
        public DbSet<Musica> Musicas => Set<Musica>();
        public DbSet<PlanoAssinatura> PlanosAssinatura => Set<PlanoAssinatura>();
        public DbSet<Assinatura> Assinaturas => Set<Assinatura>();
        public DbSet<TransacaoPagamento> TransacoesPagamento => Set<TransacaoPagamento>();
        public DbSet<Playlist> Playlists => Set<Playlist>();
        public DbSet<FavoritoMusica> FavoritosMusica => Set<FavoritoMusica>();
        public DbSet<FavoritoBanda> FavoritosBanda => Set<FavoritoBanda>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            MapearUsuarios(modelBuilder);
            MapearCatalogo(modelBuilder);
            MapearAssinaturas(modelBuilder);
            MapearPlaylists(modelBuilder);
            MapearFavoritos(modelBuilder);
        }

        private static void MapearUsuarios(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(usuario => usuario.Id);
                entity.Property(usuario => usuario.Nome).HasMaxLength(120).IsRequired();
                entity.Property(usuario => usuario.Senha).HasMaxLength(80).IsRequired();
                entity.OwnsOne(usuario => usuario.Email, email =>
                {
                    email.Property(item => item.Valor).HasColumnName("Email").HasMaxLength(200).IsRequired();
                    email.HasIndex(item => item.Valor).IsUnique();
                });
            });
        }

        private static void MapearCatalogo(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Banda>(entity =>
            {
                entity.HasKey(banda => banda.Id);
                entity.Property(banda => banda.Nome).HasMaxLength(120).IsRequired();
                entity.Property(banda => banda.Descricao).HasMaxLength(500);
                entity.HasIndex(banda => banda.Nome);
            });

            modelBuilder.Entity<Album>(entity =>
            {
                entity.HasKey(album => album.Id);
                entity.Property(album => album.Titulo).HasMaxLength(160).IsRequired();
            });

            modelBuilder.Entity<Musica>(entity =>
            {
                entity.HasKey(musica => musica.Id);
                entity.Property(musica => musica.Titulo).HasMaxLength(160).IsRequired();
                entity.HasIndex(musica => musica.Titulo);
            });
        }

        private static void MapearAssinaturas(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlanoAssinatura>(entity =>
            {
                entity.HasKey(plano => plano.Id);
                entity.Property(plano => plano.Nome).HasMaxLength(80).IsRequired();
                entity.Property(plano => plano.Descricao).HasMaxLength(300);
                entity.OwnsOne(plano => plano.Preco, preco =>
                {
                    preco.Property(item => item.Valor).HasColumnName("Preco").HasColumnType("decimal(10,2)");
                });
            });

            modelBuilder.Entity<Assinatura>(entity =>
            {
                entity.HasKey(assinatura => assinatura.Id);
            });

            modelBuilder.Entity<TransacaoPagamento>(entity =>
            {
                entity.HasKey(transacao => transacao.Id);
                entity.Property(transacao => transacao.Status).HasConversion<string>();
                entity.OwnsOne(transacao => transacao.Valor, valor =>
                {
                    valor.Property(item => item.Valor).HasColumnName("Valor").HasColumnType("decimal(10,2)");
                });
                entity.OwnsOne(transacao => transacao.NumeroCartaoMock, cartao =>
                {
                    cartao.Property(item => item.Valor).HasColumnName("NumeroCartaoMock").HasMaxLength(30);
                });
            });
        }

        private static void MapearPlaylists(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Playlist>(entity =>
            {
                entity.HasKey(playlist => playlist.Id);
                entity.Property(playlist => playlist.Nome).HasMaxLength(120).IsRequired();
                entity.Ignore(playlist => playlist.MusicasIds);
                entity.Property<List<Guid>>("_musicasIds").HasColumnName("MusicasIds");
            });
        }

        private static void MapearFavoritos(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FavoritoMusica>(entity =>
            {
                entity.HasKey(favorito => favorito.Id);
                entity.HasIndex(favorito => new { favorito.UsuarioId, favorito.MusicaId }).IsUnique();
            });

            modelBuilder.Entity<FavoritoBanda>(entity =>
            {
                entity.HasKey(favorito => favorito.Id);
                entity.HasIndex(favorito => new { favorito.UsuarioId, favorito.BandaId }).IsUnique();
            });
        }

    }
}
