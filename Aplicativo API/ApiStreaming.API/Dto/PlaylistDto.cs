namespace ApiStreaming.API.Dto
{
    public class PlaylistDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int UsuarioID { get; set; }
        public string FotoPLaylist { get; set; } = string.Empty;

    }
}
