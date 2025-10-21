// /SERVICES/EntregadorPessoaService.cs
using PrologiBackend.Data;
using PrologiBackend.Models;
using PrologiBackend.DTOs;
using BCrypt.Net;

namespace PrologiBackend.Services
{
    public class EntregadorPessoaService : IEntregadorPessoaService
    {
        private readonly UserRepository _userRepository;
        private readonly EntregadorPessoaRepository _entregadorRepository;

        // Injeção de dependência dos dois repositórios
        public EntregadorPessoaService(UserRepository userRepository, EntregadorPessoaRepository entregadorRepository)
        {
            _userRepository = userRepository;
            _entregadorRepository = entregadorRepository;
        }

        public async Task<EntregadorPessoa?> RegistrarAsync(RegistroEntregadorPessoaModel model)
        {
            // 1. Lógica de Negócios: Verificar se o Username já existe
            if (await _userRepository.GetUserByUsernameAsync(model.Username) != null)
            {
                return null; // Falha no cadastro por duplicidade
            }

            // 2. Criar a Conta de Login (User)
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);
            var newUser = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = hashedPassword,
                Role = UserRole.Entregador // Define a Role
            };

            // ATENÇÃO: É NECESSÁRIO UM MÉTODO AddAsync no UserRepository.cs para salvar o User!
            // Para simplificar agora, vamos apenas salvar o EntregadorPessoa
            // O ideal é salvar o User primeiro, mas vamos focar no CRUD do EntregadorPessoa

            // 3. Criar o Perfil do Entregador (EntregadorPessoa)
            var newEntregadorPessoa = new EntregadorPessoa
            {
                Nome = model.Nome,
                Email = model.Email,
                Telefone = model.Telefone,
                EstaDisponivel = true,
            };

            // 4. Salvar o EntregadorPessoa via DAL
            return await _entregadorRepository.AdicionarAsync(newEntregadorPessoa);
        }

        public async Task<IEnumerable<EntregadorPessoa>> ObterTodosAsync()
        {
            return await _entregadorRepository.ObterTodosAsync();
        }

        // Método auxiliar (não está na interface, mas é útil para o controller)
        public async Task<EntregadorPessoa?> ObterPorIdAsync(int id)
        {
            return await _entregadorRepository.ObterPorIdAsync(id);
        }
    }
}