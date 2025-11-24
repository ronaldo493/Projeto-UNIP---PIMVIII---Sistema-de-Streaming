namespace ApiStreaming.API.Dto
{
    public class LoginResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Permissao { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}
