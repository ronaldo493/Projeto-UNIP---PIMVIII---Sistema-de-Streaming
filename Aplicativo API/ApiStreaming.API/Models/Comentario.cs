using System;

namespace ApiStreaming.API.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public int PlaylistID { get; set; }
        public int UsuarioID { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public string NomeUsuario { get; set; }
    }
}