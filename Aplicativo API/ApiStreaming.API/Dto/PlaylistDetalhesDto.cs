using ApiStreaming.API.Dto;

public class PlaylistDetalhesDto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string NomeCriador { get; set; }
    public List<ConteudoDto> Musicas { get; set; } = new();
}
