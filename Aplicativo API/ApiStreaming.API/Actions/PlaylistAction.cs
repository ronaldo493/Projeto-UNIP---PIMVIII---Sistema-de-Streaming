using ApiStreaming.API.Dto;
using ApiStreaming.API.Repositories;
using ApiStreaming.API.Models;
using System;
using System.Collections.Generic;

namespace ApiStreaming.API.Actions
{
    public class PlaylistAction : IDisposable
    {
        private readonly PlaylistRepository _repo;

        public PlaylistAction(PlaylistRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        // -----------------------------------------------------------
        // PLAYLIST
        // -----------------------------------------------------------
        public Playlist CriarPlaylist(PlaylistDto dto)
        {
            return _repo.CriarPlaylist(dto);
        }

        public List<Playlist> ObterTodasPlaylistCriador(int idcriador)
        {
            return _repo.ObterTodasPlaylistCriador(idcriador);
        }

        public List<Playlist> ObterTodasPlaylists()
        {
            return _repo.ObterTodasPlaylists();
        }

        public PlaylistDetalhesDto ObterMusicasByPlaylist(int idplaylist)
        {
            return _repo.ObterMusicasByPlaylist(idplaylist);
        }

        public Playlist AtualizarPlaylist(int id, PlaylistDto dto)
        {
            return _repo.AtualizarPlaylist(id, dto);
        }

        // -----------------------------------------------------------
        // ITEM PLAYLIST
        // -----------------------------------------------------------
        public ItemPlaylist AdicionarItemPlaylist(ItemPlaylistDto dto)
        {
            return _repo.AdicionarItemPlaylist(dto);
        }

        public ItemPlaylist ApagarItemPlaylist(ItemPlaylistDto dto)
        {
            return _repo.ApagarItemPlaylist(dto);
        }

        // -----------------------------------------------------------
        // COMENTÁRIOS
        // -----------------------------------------------------------
        public Comentario CriarComentario(ComentarioDto dto)
        {
            return _repo.CriarComentario(dto);
        }

        public IEnumerable<Comentario> ListarComentarios(int playlistId)
        {
            return _repo.ListarComentarios(playlistId);
        }
    }
}
