using System.Text.Json.Serialization;
using Microsoft.Maui.Controls;
using System.IO;
using System;

namespace PlayMusicArtista.Models
{
    public class Conteudo
    {
        public int Id { get; set; }

        // mapeia "titulo" do JSON
        [JsonPropertyName("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [JsonPropertyName("tipo")]
        public string Tipo { get; set; } = string.Empty;

        // se a API retorna "criadorID" (minúsculas), mapeie explicitamente
        [JsonPropertyName("criadorID")]
        public int CriadorID { get; set; }

        [JsonPropertyName("nomeCriador")]
        public string NomeCriador { get; set; } = string.Empty;

        [JsonPropertyName("arquivo")]
        public string Arquivo { get; set; } = string.Empty;

        [JsonPropertyName("qtdVisualizacoes")]
        public int? QtdVisualizacoes { get; set; }

        // >>> A propriedade que faltava (mapeia "imagem" do JSON)
        [JsonPropertyName("imagem")]
        public string Imagem { get; set; } = string.Empty;

        // Propriedade auxiliar para XAML: fornece o título no binding "Nome"
        [JsonIgnore]
        public string Nome => Titulo;

        // Propriedade auxiliar para XAML: converte a string base64 (ou data URI) em ImageSource
        [JsonIgnore]
        public ImageSource FotoPerfil
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Imagem))
                    return null;

                var base64 = Imagem;
                // Remove prefixo "data:image/...;base64," se existir
                if (base64.Contains(","))
                    base64 = base64.Substring(base64.IndexOf(',') + 1);

                try
                {
                    var bytes = Convert.FromBase64String(base64);
                    return ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}
