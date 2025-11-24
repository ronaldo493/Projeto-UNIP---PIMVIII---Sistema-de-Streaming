using ApiStreaming.API.Data;
using ApiStreaming.API.Dto;
using ApiStreaming.API.Models;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApiStreaming.API.Repositories
{
    public class UsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        //CRIAÇÃO
        public bool Create(UsuarioDto dto)
        {
            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email.ToLower(),
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha)
            };

            _context.Usuario.Add(usuario);
            _context.SaveChanges();

            dto.Id = usuario.Id;
            return true;
        }

        //ALTERAÇÃO
        public bool Update(int id, UsuarioDto dto)
        {
            var usuario = _context.Usuario.Find(id);
            if (usuario == null) return false;

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;

            //só altera se a senha foi enviada
            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
            }

            _context.SaveChanges();
            return true;
        }
    }
}
