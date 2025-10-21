// /Services/UserService.cs

using PrologiBackend.Data; // Para usar o UserRepository
using PrologiBackend.Models; // Para usar a classe User
using Microsoft.Extensions.Configuration; // Para ler o segredo JWT
using System.Security.Claims; // Para as claims do JWT (Role, ID)
using System.IdentityModel.Tokens.Jwt; // Para o Handler do JWT
using Microsoft.IdentityModel.Tokens; // Para as chaves de segurança
using System.Text; // Para codificar a chave
using BCrypt.Net; // Para o Hash de Senha

namespace PrologiBackend.Services
{
    // Vamos usar a interface IUserService para manter a organização, mesmo no projeto único
    public interface IUserService
    {
        User? Authenticate(string username, string password);
        string GenerateJwtToken(User user);
    }

    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        private readonly IConfiguration _configuration;

        // Injeção de dependência do Repositório e da Configuração
        public UserService(UserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        // 1. Lógica de Autenticação
        public User? Authenticate(string username, string password)
        {
            // Busca o usuário na DAL. Usamos .Result para simplificar o sync/async aqui.
            var user = _userRepository.GetUserByUsernameAsync(username).Result;

            if (user == null)
                return null; // Usuário não encontrado

            // Verifica a senha: Compara a senha informada com o hash armazenado
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            return isPasswordValid ? user : null; // Retorna o usuário se a senha for válida
        }

        // 2. Geração do Token JWT
        public string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            // Lê a chave secreta do appsettings.json
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada."));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Inclui o Id e a Role (Perfil) nas Claims do token
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(7), // Token válido por 7 dias
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}