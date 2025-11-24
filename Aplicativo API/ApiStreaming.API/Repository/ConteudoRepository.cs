using ApiStreaming.API.Data;
using ApiStreaming.API.Dto;
using ApiStreaming.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ApiStreaming.API.Repositories
{
    public class ConteudoRepository
    {
        private readonly AppDbContext _context;

        public ConteudoRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // -----------------------------------------------------------
        // CONTEÚDO
        // -----------------------------------------------------------

        public Conteudo CriarConteudo(ConteudoDto dto)
        {
            var model = new Conteudo
            {
                Titulo = dto.Titulo,
                Tipo = dto.Tipo,
                CriadorID = dto.CriadorID,
                Arquivo = dto.Arquivo,
                QtdVisualizacoes = 0,
                Imagem = dto.Imagem
            };

            _context.Conteudo.Add(model);
            _context.SaveChanges();
            return model;
        }

        public IEnumerable<ConteudoDto> ObterTodosConteudos()
        {
            return _context.Conteudo
                .Join(
                    _context.Usuario,
                    c => c.CriadorID,
                    u => u.Id,
                    (c, u) => new ConteudoDto
                    {
                        Id = c.Id,
                        Titulo = c.Titulo,
                        Tipo = c.Tipo,
                        CriadorID = c.CriadorID,
                        NomeCriador = u.Nome,
                        QtdVisualizacoes = c.QtdVisualizacoes,
                        Imagem= c.Imagem
                    }
                )
                .ToList();
        }

        public IEnumerable<ConteudoDto> ObterTop10Musicas()
        {
            return _context.Conteudo
                .OrderByDescending(c => c.QtdVisualizacoes)     // 2. Ordena pelos mais visualizados
                .Take(10)                                       // 3. Pega os 10 primeiros
                .Join(                                          // 4. JOIN com usuário
                    _context.Usuario,
                    c => c.CriadorID,
                    u => u.Id,
                    (c, u) => new ConteudoDto
                    {
                        Id = c.Id,
                        Titulo = c.Titulo,
                        Tipo = c.Tipo,
                        CriadorID = c.CriadorID,
                        NomeCriador = u.Nome,
                        QtdVisualizacoes = c.QtdVisualizacoes,
                        Imagem = c.Imagem
                    }
                )
                .ToList();
        }


        public IEnumerable<ConteudoDto> ObterTop10MusicasCriador(int criadorId)
        {
            return _context.Conteudo
                .Where(c => c.CriadorID == criadorId)
                .OrderByDescending(c => c.QtdVisualizacoes)     // 2. Ordena pelos mais visualizados
                .Take(10)                                       // 3. Pega os 10 primeiros
                .Join(                                          // 4. JOIN com usuário
                    _context.Usuario,
                    c => c.CriadorID,
                    u => u.Id,
                    (c, u) => new ConteudoDto
                    {
                        Id = c.Id,
                        Titulo = c.Titulo,
                        Tipo = c.Tipo,
                        CriadorID = c.CriadorID,
                        NomeCriador = u.Nome,
                        QtdVisualizacoes = c.QtdVisualizacoes,
                        Imagem = c.Imagem
                    }
                )
                .ToList();
        }

        public Conteudo ReproduzirConteudo(int id)
        {
            var conteudo = _context.Conteudo.Find(id);
            if (conteudo == null) return null;

            conteudo.QtdVisualizacoes++;
            _context.SaveChanges();

            return conteudo;
        }


        public Conteudo AtualizarConteudo(int id, ConteudoDto dto)
        {
            var model = _context.Conteudo.Find(id);
            if (model == null) return null;

            model.Titulo = dto.Titulo;
            model.Tipo = dto.Tipo;
            model.CriadorID = dto.CriadorID;
            model.Arquivo = dto.Arquivo;

            _context.SaveChanges();
            return model;
        }
    }
}
