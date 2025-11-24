namespace ApiStreaming.API.Dto
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public int PlaylistID { get; set; }
        public int UsuarioID { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public string NomeUsuario { get; set; }

    }
}
