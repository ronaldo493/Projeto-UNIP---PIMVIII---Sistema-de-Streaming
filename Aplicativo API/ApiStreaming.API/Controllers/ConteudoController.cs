using ApiStreaming.API.Actions;
using ApiStreaming.API.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ApiStreaming.API.Controllers
{
    [Route("conteudo")]
    [ApiController]
    //[Authorize]
    public class ConteudoController : ControllerBase
    {
        private readonly ConteudoAction _action;

        public ConteudoController(ConteudoAction action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        // -----------------------------------------------------------
        // CONTEÚDO
        // -----------------------------------------------------------

        //CLIENTE E CRIADOR
        [HttpGet("conteudo/{id}")]
        public IActionResult ReproduzirConteudo(int id)
        {
            return Ok(_action.ReproduzirConteudo(id));
        }

        //CLIENTE
        [HttpGet("conteudo")]
        public IActionResult ObterTodosConteudos()
        {
            return Ok(_action.ObterTodosConteudos());
        }

        //CLIENTE
        [HttpGet("top10")]
        public IActionResult ObterTop10Musicas()
        {
            return Ok(_action.ObterTop10Musicas());
        }

        //CRIADOR
        [HttpGet("top10/{idcriador}")]
        public IActionResult ObterTop10MusicasCriador(int idcriador)
        {
            return Ok(_action.ObterTop10MusicasCriador(idcriador));
        }

        //CRIADOR
        [HttpPost("conteudo")]
        public IActionResult CriarConteudo([FromBody] ConteudoDto dto)
        {
            return Ok(_action.CriarConteudo(dto));
        }

        //CRIADOR
        [HttpPut("conteudo/{id}")]
        public IActionResult AtualizarConteudo(int id, [FromBody] ConteudoDto dto)
        {
            return Ok(_action.AtualizarConteudo(id, dto));
        }
    }
}
