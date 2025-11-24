namespace ApiStreaming.API.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int UsuarioID { get; set; }
        public string FotoPLaylist { get; set; } = string.Empty;
    }
}