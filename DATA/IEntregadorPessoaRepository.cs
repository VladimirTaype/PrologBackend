// /DATA/IEntregadorPessoaRepository.cs
using PrologiBackend.Models;

namespace PrologiBackend.Data
{
    public interface IEntregadorPessoaRepository
    {
        // CRUD: Create, Read (All), Read (One)
        Task<EntregadorPessoa> AdicionarAsync(EntregadorPessoa entregador);
        Task<IEnumerable<EntregadorPessoa>> ObterTodosAsync();
        Task<EntregadorPessoa?> ObterPorIdAsync(int id);

        // Task<EntregadorPessoa> AtualizarAsync(EntregadorPessoa entregador);
        // Task<bool> DeletarAsync(int id);
    }
}