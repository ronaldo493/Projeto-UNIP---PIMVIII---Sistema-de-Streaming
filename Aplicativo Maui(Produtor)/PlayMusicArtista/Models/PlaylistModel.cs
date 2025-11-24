using System.Text.Json.Serialization;

namespace PlayMusicArtista.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int UsuarioID { get; set; }

        private string _fotoBase64 = string.Empty;

        // Campo que vem da API
        [JsonPropertyName("fotoPLaylist")]
        public string FotoPLaylist
        {
            get => _fotoBase64;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _fotoBase64 = string.Empty;
                    return;
                }

                // Remove prefixo "data:image/xxx;base64,"
                if (value.Contains(","))
                    value = value.Substring(value.IndexOf(',') + 1);

                _fotoBase64 = value.Trim();
            }
        }

        // Mantive suas músicas exatamente como estavam.
        public List<Conteudo> Musicas { get; set; } = new List<Conteudo>();
    }
}
