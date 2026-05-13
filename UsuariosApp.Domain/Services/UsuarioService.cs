using FluentValidation;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UsuariosApp.Domain.Dtos;
using UsuariosApp.Domain.Entities;
using UsuariosApp.Domain.Interfaces.Repositories;
using UsuariosApp.Domain.Interfaces.Services;
using UsuariosApp.Domain.Validations;

namespace UsuariosApp.Domain.Services
{
    /// <summary>
    /// Classe de serviço para implementar as operações 
    /// do dominío para a entidade Usuário.
    /// </summary>
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPerfilRepository _perfilRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository, IPerfilRepository perfilRepository)
        {
            _usuarioRepository = usuarioRepository;
            _perfilRepository = perfilRepository;
        }

        public AutenticarUsuarioResponse AutenticarUsuario(AutenticarUsuarioRequest request)
        {
            throw new NotImplementedException();
        }

        public CriarUsuarioResponse CriarUsuario(CriarUsuarioRequest request)
        {
            #region Capturando e validando os dados do usuário

            var usuario = new Usuario
            {
                Nome = request.nome,
                Email = request.email,
                Senha = request.senha                
            };

            var validation = new UsuarioValidation();
            var result = validation.Validate(usuario);

            if(!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }

            #endregion

            #region Verificar se o email já está cadastrado para outro usuário

            if(_usuarioRepository.ObterPorEmail(usuario.Email) != null)
            {
                throw new ApplicationException("O email informado já está cadastrado. Tente outro.");
            }

            #endregion

            #region Criptografar a senha

            usuario.Senha = CriptografarSenhaSha256(usuario.Senha);

            #endregion

            #region Associar o usuário ao Perfil 'Operador'

            var perfil = _perfilRepository.ObterPorNome("OPERADOR");
            
            if(perfil == null)
            {
                throw new Exception("Erro ao obter perfil.");
            }

            usuario.PerfilId = perfil.Id;

            #endregion

            #region Salvar o usuário no banco de dados

            _usuarioRepository.Inserir(usuario);

            #endregion

            return new CriarUsuarioResponse(
                    mensagem : "Usuário cadastrado com sucesso!",
                    usuarioId : usuario.Id,
                    nome : usuario.Nome,
                    email : usuario.Email,
                    perfil : perfil.Nome,
                    dataHora : usuario.DataHoraCriacao
                );            
        }

        private string CriptografarSenhaSha256(string senha)
        {
            using SHA256 sha256 = SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            byte[] hashBytes = sha256.ComputeHash(bytes);

            var builder = new StringBuilder();

            foreach (byte b in hashBytes)
                builder.Append(b.ToString("x2"));

            return builder.ToString();
        }
    }
}
