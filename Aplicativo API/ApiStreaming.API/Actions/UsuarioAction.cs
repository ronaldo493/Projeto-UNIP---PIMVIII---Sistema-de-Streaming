using ApiStreaming.API.Dto;
using ApiStreaming.API.Repositories;
using System;
using System.Collections.Generic;

namespace ApiStreaming.API.Actions
{
    //Classe responsável por encapsular a lógica de negócios relacionada a atendimentos
    public class UsuarioAction : IDisposable
    {
        //Referência ao repositório que irá acessar os dados
        private readonly UsuarioRepository _repo;

        //Construtor recebe o repositório via injeção de dependência
        public UsuarioAction(UsuarioRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }


        public bool CreateUsuario(UsuarioDto dto)
        {
            return _repo.Create(dto);
        }

        public bool UpdateUsuario(int id, UsuarioDto dto)
        {
            return _repo.Update(id, dto);
        }

    }
}
