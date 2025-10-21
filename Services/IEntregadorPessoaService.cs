// /Services/IEntregadorPessoaService.cs

using PrologiBackend.Models;
using PrologiBackend.DTOs;

namespace PrologiBackend.Services
{
    public interface IEntregadorPessoaService
    {
        // 1. Método de Cadastro
        Task<EntregadorPessoa> RegistrarAsync(RegistroEntregadorPessoaModel model);

        // 2. Método de Listagem
        Task<IEnumerable<EntregadorPessoa>> ObterTodosAsync();

        // 3. Método de Leitura por ID (ESTE É O MÉTODO QUE FALTAVA!)
        Task<EntregadorPessoa> ObterPorIdAsync(int id);

        // Adicionaríamos os métodos Update e Delete aqui no futuro.
    }
}