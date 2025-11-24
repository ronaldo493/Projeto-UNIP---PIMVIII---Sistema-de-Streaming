using PlayMusicArtista.Models;

namespace PlayMusicArtista.Utils
{
    public static class Session
    {
        public static Usuario UsuarioAtual { get; set; } = new Usuario();

        // Token JWT retornado pela API
        public static string Token { get; set; } = string.Empty;
    }
}
