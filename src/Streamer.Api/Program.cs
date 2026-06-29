using System.Text.Json.Serialization;
using Streamer.Infrastructure;
using Streamer.Infrastructure.Dados;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AdicionarInfraestruturaStreamer(builder.Configuration);

var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => new
{
    nome = "Streamer API",
    descricao = "Web API escolar com DDD, EF Core, SQLite e pagamento mockado.",
    usuarioDemo = "aluno@demo.com / 123456"
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StreamerDbContext>();
    await InicializadorBanco.AplicarMigrations(dbContext);
}

app.Run();
