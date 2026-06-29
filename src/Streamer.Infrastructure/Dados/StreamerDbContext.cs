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
            Seed(modelBuilder);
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

        private static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasData(new
            {
                Id = IdsFixos.UsuarioDemo,
                Nome = "Aluno Demo",
                Senha = "123456",
                CriadoEm = new DateTime(2026, 06, 29, 12, 0, 0, DateTimeKind.Utc)
            });
            modelBuilder.Entity<Usuario>().OwnsOne(usuario => usuario.Email).HasData(new
            {
                UsuarioId = IdsFixos.UsuarioDemo,
                Valor = "aluno@demo.com"
            });

            modelBuilder.Entity<Banda>().HasData(
                new { Id = IdsFixos.BandaByteTones, Nome = "The Byte Tones", Descricao = "Rock alternativo para noites de codigo." },
                new { Id = IdsFixos.BandaNullReference, Nome = "Null Reference", Descricao = "Synth pop com riffs de terminal." },
                new { Id = IdsFixos.BandaHorizonte, Nome = "Banda Horizonte", Descricao = "MPB independente com arranjos modernos." });

            modelBuilder.Entity<Album>().HasData(
                new { Id = IdsFixos.AlbumCompileAgain, Titulo = "Compile Again", AnoLancamento = 2024, BandaId = IdsFixos.BandaByteTones },
                new { Id = IdsFixos.AlbumStackTraceLove, Titulo = "Stack Trace Love", AnoLancamento = 2025, BandaId = IdsFixos.BandaNullReference },
                new { Id = IdsFixos.AlbumCidadeSolar, Titulo = "Cidade Solar", AnoLancamento = 2023, BandaId = IdsFixos.BandaHorizonte });

            modelBuilder.Entity<Musica>().HasData(
                new { Id = IdsFixos.MusicaBuildVerde, Titulo = "Build Verde", DuracaoEmSegundos = 184, BandaId = IdsFixos.BandaByteTones, AlbumId = IdsFixos.AlbumCompileAgain },
                new { Id = IdsFixos.MusicaHotReload, Titulo = "Hot Reload", DuracaoEmSegundos = 201, BandaId = IdsFixos.BandaByteTones, AlbumId = IdsFixos.AlbumCompileAgain },
                new { Id = IdsFixos.MusicaObjetoPerdido, Titulo = "Objeto Perdido", DuracaoEmSegundos = 223, BandaId = IdsFixos.BandaNullReference, AlbumId = IdsFixos.AlbumStackTraceLove },
                new { Id = IdsFixos.MusicaNoiteAssincrona, Titulo = "Noite Assincrona", DuracaoEmSegundos = 198, BandaId = IdsFixos.BandaNullReference, AlbumId = IdsFixos.AlbumStackTraceLove },
                new { Id = IdsFixos.MusicaManhaDomingo, Titulo = "Manha de Domingo", DuracaoEmSegundos = 216, BandaId = IdsFixos.BandaHorizonte, AlbumId = IdsFixos.AlbumCidadeSolar });

            modelBuilder.Entity<PlanoAssinatura>().HasData(
                new { Id = IdsFixos.PlanoIndividual, Nome = "Individual", Descricao = "Pagamento aprovado na simulacao." },
                new { Id = IdsFixos.PlanoPremium, Nome = "Premium", Descricao = "Pagamento negado na simulacao." });
            modelBuilder.Entity<PlanoAssinatura>().OwnsOne(plano => plano.Preco).HasData(
                new { PlanoAssinaturaId = IdsFixos.PlanoIndividual, Valor = 19.90m },
                new { PlanoAssinaturaId = IdsFixos.PlanoPremium, Valor = 29.90m });

            modelBuilder.Entity<Assinatura>().HasData(new
            {
                Id = IdsFixos.AssinaturaDemo,
                UsuarioId = IdsFixos.UsuarioDemo,
                PlanoAssinaturaId = IdsFixos.PlanoIndividual,
                Ativa = true,
                IniciadaEm = new DateTime(2026, 06, 29, 12, 10, 0, DateTimeKind.Utc),
                EncerradaEm = (DateTime?)null
            });
        }
    }
}
