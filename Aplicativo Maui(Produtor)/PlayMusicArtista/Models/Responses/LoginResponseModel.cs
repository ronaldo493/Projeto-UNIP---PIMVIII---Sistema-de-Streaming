namespace PlayMusicArtista.Models.Responses
{
    public class LoginResponseModel
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioResponse Usuario { get; set; } = new UsuarioResponse();
    }

    public class UsuarioResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FotoPerfil { get; set; } = string.Empty; // opcional, caso venha na API
    }
}
