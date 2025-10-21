using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrologiBackend.Data;
using PrologiBackend.Models;

namespace PrologiBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EntregadorPessoaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EntregadorPessoaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET: api/EntregadorPessoa
        // Lista todos os entregadores
        // ============================================
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var entregadores = await _context.EntregadoresPessoas.ToListAsync();
            return Ok(entregadores);
        }

        // ============================================
        // GET: api/EntregadorPessoa/{id}
        // Busca um entregador específico
        // ============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entregador = await _context.EntregadoresPessoas.FirstOrDefaultAsync(e => e.Id == id);

            if (entregador == null)
                return NotFound(new { message = "Entregador não encontrado." });

            return Ok(entregador);
        }

        // ============================================
        // POST: api/EntregadorPessoa
        // Cadastra um novo entregador
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EntregadorPessoa entregador)
        {
            if (entregador == null)
                return BadRequest(new { message = "Dados inválidos." });

            _context.EntregadoresPessoas.Add(entregador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entregador.Id }, entregador);
        }

        // ============================================
        // PUT: api/EntregadorPessoa/{id}
        // Atualiza dados de um entregador existente
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] EntregadorPessoa entregadorAtualizado)
        {
            var entregador = await _context.EntregadoresPessoas.FirstOrDefaultAsync(e => e.Id == id);
            if (entregador == null)
                return NotFound(new { message = "Entregador não encontrado." });

            // Atualiza os campos existentes
            entregador.Nome = entregadorAtualizado.Nome;
            entregador.Email = entregadorAtualizado.Email;
            entregador.Telefone = entregadorAtualizado.Telefone;
            entregador.Cpf = entregadorAtualizado.Cpf;
            entregador.EstaDisponivel = entregadorAtualizado.EstaDisponivel;

            _context.EntregadoresPessoas.Update(entregador);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Entregador atualizado com sucesso!" });
        }

        // ============================================
        // DELETE: api/EntregadorPessoa/{id}
        // Exclui um entregador do sistema
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entregador = await _context.EntregadoresPessoas.FirstOrDefaultAsync(e => e.Id == id);
            if (entregador == null)
                return NotFound(new { message = "Entregador não encontrado." });

            _context.EntregadoresPessoas.Remove(entregador);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Entregador excluído com sucesso!" });
        }
    }
}
