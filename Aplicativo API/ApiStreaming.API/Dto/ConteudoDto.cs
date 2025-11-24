namespace ApiStreaming.API.Dto
{
    public class ConteudoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int CriadorID { get; set; }
        public string NomeCriador { get; set; } = string.Empty;
        public string Arquivo { get; set; } = string.Empty;
        public int? QtdVisualizacoes { get; set; }
        public string Imagem { get; set; } = string.Empty;
    }
}
