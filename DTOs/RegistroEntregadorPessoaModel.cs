using System.ComponentModel.DataAnnotations;

namespace PrologiBackend.DTOs
{
    // Modelo que o React enviará para cadastrar um novo entregador/usuário
    public class RegistroEntregadorPessoaModel
    {
        // Dados do User (para Login)
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        // Dados do Entregador (Nome, Telefone, Email)
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Telefone { get; set; } = string.Empty;
    }
}
