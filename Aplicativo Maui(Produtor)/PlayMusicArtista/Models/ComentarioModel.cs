namespace PlayMusicArtista.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public int PlaylistID { get; set; }
        public int UsuarioID { get; set; }
        public string ComentarioValue { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
    }
}
