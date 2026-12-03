using Encurtador_Url.Server.DTOs;
using Encurtador_Url.Server.Services.AuthServices;
using Encurtador_Url.Server.Services.UrlServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Encurtador_Url.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly IUrlService _urlService;
        private readonly IAuthService _authService;

        public UrlController(IUrlService urlService, IAuthService authService)
        {
            _urlService = urlService;
            _authService = authService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> shorten(ToShorten dto)
        {
            var userId = _authService.GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Faça login para encurtar URLs." });

            var existing = await _urlService.getByUser(dto.Url, userId);
            if (existing == null)
            {
                var count = await _urlService.countByUser(userId);
                var permitted = await _authService.PermittedRole(count);
                if (permitted.Data != true)
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        limitReached = true,
                        message = "Limite de URLs atingido para o seu plano."
                    });
            }

            var url = existing ?? await _urlService.shorten(dto.Url, userId);
            return Ok(new
            {
                url = $"{dto.domain}/red/{url.UrlCode}"
            });
        }

        [Authorize]
        [HttpGet("status")]
        public async Task<IActionResult> status()
        {
            var userId = _authService.GetUserId();
            if (userId == null)
                return Unauthorized();

            var count = await _urlService.countByUser(userId);
            var permitted = await _authService.PermittedRole(count);
            return Ok(new
            {
                count,
                limitReached = permitted.Data != true
            });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var userId = _authService.GetUserId();
            if (userId == null)
                return Unauthorized();

            var urls = await _urlService.getAllByUser(userId);
            return Ok(urls.Select(u => new
            {
                originalUrl = u.OriginalUrl,
                code = u.UrlCode
            }));
        }

        [Authorize]
        [HttpDelete("{code}")]
        public async Task<IActionResult> delete(string code)
        {
            var userId = _authService.GetUserId();
            if (userId == null)
                return Unauthorized();

            // Só exclui URLs do próprio usuário
            return await _urlService.delete(code, userId) ? NoContent() : NotFound();
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> getShortenedUrl(string code)
        {
            var url = await _urlService.get(code);
            if (url == null)
                return NotFound();

            return Ok(new
            {
                url = url.OriginalUrl
            });
        }
    }
}
