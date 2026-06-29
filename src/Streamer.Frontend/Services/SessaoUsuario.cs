using System.Text.Json;
using Streamer.Frontend.Models;

namespace Streamer.Frontend.Services;

public static class SessaoUsuario
{
    private const string ChaveUsuario = "usuario";

    public static void DefinirUsuario(this ISession session, UsuarioResumo usuario)
    {
        session.SetString(ChaveUsuario, JsonSerializer.Serialize(usuario));
    }

    public static UsuarioResumo? ObterUsuario(this ISession session)
    {
        var json = session.GetString(ChaveUsuario);
        return string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<UsuarioResumo>(json);
    }

    public static void LimparUsuario(this ISession session)
    {
        session.Remove(ChaveUsuario);
    }
}
