using System.ComponentModel.DataAnnotations;

// O namespace DTOs segue o mesmo padrão de pastas
namespace PrologiBackend.DTOs
{
    public class LoginModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}