using ApiStreaming.API.Dto;
using ApiStreaming.API.Data;
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;

namespace ApiStreaming.API.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly AppDbContext _context;

        public AuthController(AuthService authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var email = loginDto.Email.ToLower();

            var usuario = _context.Usuario.FirstOrDefault(u => u.Email.ToLower() == email);

            if (usuario == null)
                return Unauthorized("Usuário não encontrado.");

            if (!BCrypt.Net.BCrypt.Verify(loginDto.Senha, usuario.Senha))
                return Unauthorized("Usuário ou senha inválidos.");

            // Apenas token JWT -> simples
            var token = _authService.GenerateAccessToken(usuario.Id);

            return Ok(new
            {
                Token = token,
                Usuario = new
                {
                    usuario.Id,
                    usuario.Nome,
                    usuario.Email
                }
            });
        }
    }
}
