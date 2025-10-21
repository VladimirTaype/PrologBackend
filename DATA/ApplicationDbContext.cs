using Microsoft.EntityFrameworkCore;
using PrologiBackend.Models;
using System.Collections.Generic; // Pode ser necessário dependendo de como você usa as coleções.

namespace PrologiBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Construtor necessário para a Injeção de Dependência no Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DBSet: Mapeia a classe User para a tabela 'Users' no banco de dados.
        public DbSet<User> Users { get; set; }

        // NOVO DBSET: Mapeia a classe EntregadorPessoa para a tabela 'EntregadoresPessoas'
        public DbSet<EntregadorPessoa> EntregadoresPessoas { get; set; }
    }
}