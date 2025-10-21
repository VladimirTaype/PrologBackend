// /Models/EntregadorPessoa.cs
using System.ComponentModel.DataAnnotations;

namespace PrologiBackend.Models
{
    public class EntregadorPessoa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } // Nome do Entregador

        [MaxLength(15)]
        public string Telefone { get; set; } // Telefone


        [Required]
        [MaxLength(14)]
        public string Cpf { get; set; } // CPF do entregador

        [Required]
        [EmailAddress]
        public string Email { get; set; } // E-mail de contato

        public bool EstaDisponivel { get; set; } = true; // Status de disponibilidade

        // Você pode adicionar um campo UserId aqui se quiser vincular diretamente com a tabela User
    }
}