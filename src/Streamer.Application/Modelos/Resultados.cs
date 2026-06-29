namespace Streamer.Application.Modelos
{
    public record Resultado(bool Sucesso, string Mensagem);
    public record Resultado<T>(bool Sucesso, string Mensagem, T? Dados);
}
