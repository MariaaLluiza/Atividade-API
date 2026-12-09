using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;
        public AuthController(AuthService service) { _service = service; }

        [HttpPost("registrar")]
        [AllowAnonymous]
        public IActionResult Registrar([FromBody] RegistroRequest request)
        {
            var id = _service.Registrar(request.Email, request.Senha);
            return StatusCode(201, new { id = id, mensagem = "Usuário cadastrado com sucesso." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var token = _service.Login(request.Email, request.Senha);
            if (token == null)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
            return Ok(new { token = token, tipo = "Bearer", expiraEm = "2 horas" });
        }
    }
}
