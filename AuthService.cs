using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExoApi.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ExoApi.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IConfiguration _configuration;
        public AuthService(IUsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public int Registrar(string email, string senha)
        {
            Validar(email, senha);
            if (_repository.EmailExiste(email))
                throw new InvalidOperationException("Este e-mail já está cadastrado.");
            return _repository.Criar(email, BCrypt.Net.BCrypt.HashPassword(senha));
        }

        public string Login(string email, string senha)
        {
            Validar(email, senha);
            var senhaArmazenada = _repository.BuscarSenhaPorEmail(email);
            if (senhaArmazenada == null) return null;

            bool senhaValida;
            if (senhaArmazenada.StartsWith("$2"))
                senhaValida = BCrypt.Net.BCrypt.Verify(senha, senhaArmazenada);
            else
            {
                // Compatibilidade com o usuário de exemplo do db.sql (senha antiga em texto).
                senhaValida = senhaArmazenada == senha;
                if (senhaValida)
                    _repository.AtualizarSenha(email, BCrypt.Net.BCrypt.HashPassword(senha));
            }

            if (!senhaValida) return null;
            return GerarToken(email);
        }

        private string GerarToken(string email)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[] { new Claim(ClaimTypes.Name, email) };
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private void Validar(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Informe um e-mail válido.");
            if (string.IsNullOrWhiteSpace(senha) || senha.Length < 4)
                throw new ArgumentException("A senha deve ter pelo menos 4 caracteres.");
        }
    }
}
