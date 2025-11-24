using ApiStreaming.API.Data;
using ApiStreaming.API.Dto;
using ApiStreaming.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ApiStreaming.API.Repositories
{
    public class PlaylistRepository
    {
        private readonly AppDbContext _context;

        public PlaylistRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        // -----------------------------------------------------------
        // PLAYLIST
        // -----------------------------------------------------------
        public Playlist CriarPlaylist(PlaylistDto dto)
        {
            var model = new Playlist
            {
                Nome = dto.Nome,
                UsuarioID = dto.UsuarioID,
                FotoPLaylist = dto.FotoPLaylist
            };

            _context.Playlist.Add(model);
            _context.SaveChanges();
            return model;
        }

        public List<Playlist> ObterTodasPlaylistCriador(int idcriador)
        {
            return _context.Playlist
                .Where(p => p.UsuarioID == idcriador)
                .ToList();
        }

        public List<Playlist> ObterTodasPlaylists()
        {
            return _context.Playlist
                .ToList();
        }


        public PlaylistDetalhesDto ObterMusicasByPlaylist(int idplaylist)
        {
            // 1 - Busca a playlist
            var playlist = _context.Playlist.FirstOrDefault(p => p.Id == idplaylist);

            if (playlist == null)
                return null;

            // 2 - Nome do criador
            var criador = _context.Usuario.FirstOrDefault(u => u.Id == playlist.UsuarioID);

            // 3 - JOIN PlaylistItem → Conteudo → Usuario
            var musicas = _context.ItemPlaylist
                .Where(pi => pi.PlaylistID == idplaylist)
                .Join(
                    _context.Conteudo,
                    pi => pi.ConteudoID,
                    c => c.Id,
                    (pi, c) => new { pi, c }
                )
                .Join(
                    _context.Usuario,
                    x => x.c.CriadorID,
                    u => u.Id,
                    (x, u) => new ConteudoDto
                    {
                        Id = x.c.Id,
                        Titulo = x.c.Titulo,
                        Tipo = x.c.Tipo,
                        CriadorID = x.c.CriadorID,
                        NomeCriador = u.Nome,
                        QtdVisualizacoes = x.c.QtdVisualizacoes,
                        Imagem = x.c.Imagem
                    }
                )
                .ToList();

            // 4 - Retorna DTO completo
            return new PlaylistDetalhesDto
            {
                Id = playlist.Id,
                Nome = playlist.Nome,
                NomeCriador = criador?.Nome ?? "Desconhecido",
                Musicas = musicas
            };
        }

        public Playlist AtualizarPlaylist(int id, PlaylistDto dto)
        {
            var model = _context.Playlist.Find(id);
            if (model == null) return null;

            // Atualiza somente se veio um valor válido no DTO
            if (!string.IsNullOrWhiteSpace(dto.Nome))
                model.Nome = dto.Nome;

            if (dto.UsuarioID != null && dto.UsuarioID > 0)
                model.UsuarioID = dto.UsuarioID;

            if (!string.IsNullOrWhiteSpace(dto.FotoPLaylist))
                model.FotoPLaylist = dto.FotoPLaylist;

            _context.SaveChanges();
            return model;
        }

        // -----------------------------------------------------------
        // ITEM PLAYLIST
        // -----------------------------------------------------------

        public ItemPlaylist AdicionarItemPlaylist(ItemPlaylistDto dto)
        {
            var model = new ItemPlaylist
            {
                PlaylistID = dto.PlaylistID,
                ConteudoID = dto.ConteudoID
            };

            _context.ItemPlaylist.Add(model);
            _context.SaveChanges();
            return model;
        }

        public ItemPlaylist ApagarItemPlaylist(ItemPlaylistDto dto)
        {
            var model = _context
                .ItemPlaylist
                .FirstOrDefault(x => x.PlaylistID == dto.PlaylistID && x.ConteudoID == dto.ConteudoID);

            if (model == null)
                return null;

            _context.SaveChanges();
            return model;
        }

        // -----------------------------------------------------------
        // COMENTÁRIOS
        // -----------------------------------------------------------

        public Comentario CriarComentario(ComentarioDto dto)
        {
            var model = new Comentario
            {
                PlaylistID = dto.PlaylistID,
                UsuarioID = dto.UsuarioID,
                Texto = dto.Texto,
                DataCriacao = DateTime.UtcNow,
                NomeUsuario = dto.NomeUsuario
            };

            _context.Comentario.Add(model);
            _context.SaveChanges();
            return model;
        }

        public IEnumerable<Comentario> ListarComentarios(int playlistId)
        {
            return _context.Comentario
                .Where(x => x.PlaylistID == playlistId)
                .OrderByDescending(x => x.DataCriacao)
                .ToList();
        }
    }
}
