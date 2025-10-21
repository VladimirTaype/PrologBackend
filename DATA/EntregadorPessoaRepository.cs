// /DATA/EntregadorPessoaRepository.cs
using Microsoft.EntityFrameworkCore;
using PrologiBackend.Models;

namespace PrologiBackend.Data
{
    public class EntregadorPessoaRepository : IEntregadorPessoaRepository
    {
        private readonly ApplicationDbContext _context;

        public EntregadorPessoaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EntregadorPessoa> AdicionarAsync(EntregadorPessoa entregador)
        {
            _context.EntregadoresPessoas.Add(entregador);
            await _context.SaveChangesAsync();
            return entregador;
        }

        public async Task<IEnumerable<EntregadorPessoa>> ObterTodosAsync()
        {
            return await _context.EntregadoresPessoas.ToListAsync();
        }

        public async Task<EntregadorPessoa?> ObterPorIdAsync(int id)
        {
            return await _context.EntregadoresPessoas.FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}