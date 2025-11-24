using ApiStreaming.API.Actions;
using ApiStreaming.API.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ApiStreaming.API.Controllers
{
    [Route("playlist")]
    [ApiController]
    //[Authorize]
    public class PlaylistController : ControllerBase
    {
        private readonly PlaylistAction _action;

        public PlaylistController(PlaylistAction action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        // -----------------------------------------------------------
        // PLAYLIST
        // -----------------------------------------------------------


        //CRIADOR
        [HttpPost("playlist")]
        public IActionResult CriarPlaylist([FromBody] PlaylistDto dto)
        {
            return Ok(_action.CriarPlaylist(dto));
        }

        //CLIENTE
        [HttpGet("todasplaylists")]
        public IActionResult ObterTodasPlaylists()
        {
            return Ok(_action.ObterTodasPlaylists());
        }

        //CRIADOR
        [HttpGet("criador/{idcriador}")]
        public IActionResult ObterTodasPlaylistCriador(int idcriador)
        {
            return Ok(_action.ObterTodasPlaylistCriador(idcriador));
        }

        //CLIENTE E CRIADOR
        [HttpGet("playlist/{idplaylist}")]
        public IActionResult ObterMusicasByPlaylist(int idplaylist)
        {
            return Ok(_action.ObterMusicasByPlaylist(idplaylist));
        }

        //CRIADOR
        [HttpPut("playlist/{id}")]
        public IActionResult AtualizarPlaylist(int id, [FromBody] PlaylistDto dto)
        {
            return Ok(_action.AtualizarPlaylist(id, dto));
        }

        // -----------------------------------------------------------
        // ITEMS DA PLAYLIST
        // -----------------------------------------------------------

        //CRIADOR
        [HttpPost("playlist/item")]
        public IActionResult AdicionarItemPlaylist([FromBody] ItemPlaylistDto dto)
        {
            return Ok(_action.AdicionarItemPlaylist(dto));
        }

        //CRIADOR
        [HttpPut("playlist/item")]
        public IActionResult ApagarItemPlaylist([FromBody] ItemPlaylistDto dto)
        {
            return Ok(_action.ApagarItemPlaylist(dto));
        }

        // -----------------------------------------------------------
        // COMENTÁRIOS
        // -----------------------------------------------------------

        //CLIENTE
        [HttpPost("comentario")]
        public IActionResult CriarComentario([FromBody] ComentarioDto dto)
        {
            return Ok(_action.CriarComentario(dto));
        }

        //CRIADOR E CLIENTE
        [HttpGet("comentario/{playlistId}")]
        public IActionResult ListarComentarios(int playlistId)
        {
            return Ok(_action.ListarComentarios(playlistId));
        }
    }
}
