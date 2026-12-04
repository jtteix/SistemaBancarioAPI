using Microsoft.AspNetCore.Mvc;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;

namespace SistemaBancarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/Auth/registrar
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioCreateDTO dto)
        {
            try
            {
                var usuario = await _authService.RegistrarAsync(dto);
                return Ok(new { mensagem = "Usuário criado com sucesso!", usuario.Id, usuario.Login, usuario.Perfil });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var token = await _authService.AutenticarAsync(dto);
                return Ok(new { token });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }
    }
}