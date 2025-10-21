// /DATA/UserRepository.cs
using Microsoft.EntityFrameworkCore;
// Garante que o using aponte para a pasta Models do seu projeto
using PrologiBackend.Models;

namespace PrologiBackend.Data
{
    // A interface é usada no Service para injeção de dependência, mas a implementação pode ser direta por enquanto.
    // public interface IUserRepository { ... } 

    public class UserRepository
    {
        // O ApplicationDbContext é o coração da DAL
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Método Read: Busca um usuário pelo nome de usuário. AGORA COM 'await'.
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            // O 'await' é obrigatório antes do FirstOrDefaultAsync
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }

        // Método Update: Usado para atualizar o usuário. AGORA COM 'await'.
        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            // O 'await' é obrigatório antes do SaveChangesAsync
            await _context.SaveChangesAsync();
            return user;
        }

        // Adicionando o método AddAsync (necessário para o fluxo unificado de cadastro)
        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}