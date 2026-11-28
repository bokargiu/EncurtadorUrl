using Encurtador_Url.Server.DTOs;
using Encurtador_Url.Server.Models;

namespace Encurtador_Url.Server.Services.AuthServices
{
    public interface IAuthService
    {
        Task<BaseResponse<string>> Login(LoginDTO dto);
        Task<BaseResponse<string>> Register(RegisterDTO dto);
        Task<BaseResponse<bool>> PermittedRole(int qtd, int?[]? vars = null);
        string? GetUserId();
    }
}
