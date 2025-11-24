using ApiStreaming.API.Actions;
using ApiStreaming.API.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ApiStreaming.API.Controllers
{
    [Route("usuarios")]
    [ApiController]
    //[Authorize]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioAction _action;

        public UsuarioController(UsuarioAction action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        [HttpPost]
        public IActionResult CreateUsuario([FromBody] UsuarioDto dto)
        {
            try
            {
                bool criado = _action.CreateUsuario(dto);
                if (!criado) return BadRequest("Não foi possível criar o usuário");
                return Ok(new { success = true });
            }
            catch (Exception e)
            {
                return BadRequest(new { success = false, message = e.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUsuario(int id, [FromBody] UsuarioDto dto)
        {
            try
            {
                bool atualizado = _action.UpdateUsuario(id, dto);
                if (!atualizado) return NotFound();
                return Ok(new { success = true });
            }
            catch (Exception e)
            {
                return BadRequest(new { success = false, message = e.Message });
            }
        }
    }
}
