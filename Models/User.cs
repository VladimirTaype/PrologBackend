using System.ComponentModel.DataAnnotations;
using System; // Necessário para usar DateTime

namespace PrologiBackend.Models
{
    public class User
    {
        [Key] // Define Id como chave primária
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } // Armazena o HASH da senha

        public UserRole Role { get; set; } // Perfil (Admin ou Entregador)

        // Campos para "Esqueci minha senha" (são anuláveis '?' porque começam vazios)
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
    }

    // Definição do Enum UserRole. Colocamos aqui para simplificar.
    public enum UserRole
    {
        Admin,
        Entregador
    }
}