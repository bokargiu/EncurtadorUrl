using Encurtador_Url.Server.DTOs;
using Encurtador_Url.Server.Services.AuthServices;
using Microsoft.AspNetCore.Mvc;

namespace Encurtador_Url.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = await _authService.Login(dto);

            if (result.StatusCode != StatusCodes.Status200OK || string.IsNullOrEmpty(result.Data))
                return Unauthorized(new { message = "Usuário ou senha inválidos." });

            return Ok(new { token = result.Data.Trim('"') });
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var result = await _authService.Register(dto);

            if (result.StatusCode < 200 || result.StatusCode >= 300)
                return StatusCode(result.StatusCode, new
                {
                    message = string.IsNullOrWhiteSpace(result.Message) ? "Não foi possível criar a conta." : result.Message
                });

            return Ok(new { message = "Conta criada com sucesso." });
        }
    }
}
