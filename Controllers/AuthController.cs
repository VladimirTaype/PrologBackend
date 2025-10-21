using Microsoft.AspNetCore.Mvc;
using PrologiBackend.DTOs; // Para usar o LoginModel
using PrologiBackend.Services; // Para usar o IUserService

namespace PrologiBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        // Construtor: Injeta o IUserService (BLL)
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")] // Rota de Login: POST /api/Auth/login
        public IActionResult Login([FromBody] LoginModel model)
        {
            // 1. Chama o UserService para autenticar
            var user = _userService.Authenticate(model.Username, model.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Nome de usuário ou senha incorretos." });
            }

            // 2. Gera o Token JWT e retorna o status 200 OK
            var token = _userService.GenerateJwtToken(user);

            return Ok(new
            {
                token = token,
                userId = user.Id,
                role = user.Role.ToString()
            });
        }
    }
}