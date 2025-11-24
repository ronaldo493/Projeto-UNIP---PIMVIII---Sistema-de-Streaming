using ApiStreaming.API.Dto;
using ApiStreaming.API.Repositories;
using ApiStreaming.API.Models;
using System;
using System.Collections.Generic;

namespace ApiStreaming.API.Actions
{
    public class ConteudoAction : IDisposable
    {
        private readonly ConteudoRepository _repo;

        public ConteudoAction(ConteudoRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        // -----------------------------------------------------------
        // CONTEÚDO
        // -----------------------------------------------------------
        public Conteudo ReproduzirConteudo(int id)
        {
            return _repo.ReproduzirConteudo(id);
        }
        public IEnumerable<ConteudoDto> ObterTodosConteudos()
        {
            return _repo.ObterTodosConteudos();
        }

        public IEnumerable<ConteudoDto> ObterTop10Musicas()
        {
            return _repo.ObterTop10Musicas();
        }
        
        public IEnumerable<ConteudoDto> ObterTop10MusicasCriador(int idcriador)
        {
            return _repo.ObterTop10MusicasCriador(idcriador);
        }

        public Conteudo CriarConteudo(ConteudoDto dto)
        {
            return _repo.CriarConteudo(dto);
        }

        public Conteudo AtualizarConteudo(int id, ConteudoDto dto)
        {
            return _repo.AtualizarConteudo(id, dto);
        }

    }
}
