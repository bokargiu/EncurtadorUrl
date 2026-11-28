using Encurtador_Url.Server.DTOs;
using Encurtador_Url.Server.Models;
using System.Security.Claims;
using System.Text.Json;

namespace Encurtador_Url.Server.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthService(HttpClient http, IHttpContextAccessor httpContextAccessor)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<BaseResponse<string>> Login(LoginDTO dto)
        {
            var response = await _http.PostAsJsonAsync("https://bokargiu.com.br/api/User/Login", dto);
            return (int)response.StatusCode == StatusCodes.Status200OK 
                    ? new BaseResponse<string>(){
                        StatusCode = (int)response.StatusCode,
                        Data = ExtractJwt(await response.Content.ReadAsStringAsync())
                        }
                    : new BaseResponse<string>(){
                        StatusCode = (int)response.StatusCode
                    };
        }

        // A API pode devolver o token puro, uma string JSON ("eyJ...") ou um objeto
        // ({ "token": "...", "data": "..." }). Procura o primeiro valor com formato de JWT.
        private static string? ExtractJwt(string body)
        {
            static bool IsJwt(string? s) => !string.IsNullOrWhiteSpace(s) && s.Count(c => c == '.') == 2 && !s.Contains(' ');

            static string? Search(JsonElement el)
            {
                switch (el.ValueKind)
                {
                    case JsonValueKind.String:
                        var s = el.GetString();
                        return IsJwt(s) ? s : null;
                    case JsonValueKind.Object:
                        foreach (var prop in el.EnumerateObject())
                            if (Search(prop.Value) is string found) return found;
                        return null;
                    case JsonValueKind.Array:
                        foreach (var item in el.EnumerateArray())
                            if (Search(item) is string found) return found;
                        return null;
                    default:
                        return null;
                }
            }

            body = body.Trim();
            if (IsJwt(body)) return body;
            try
            {
                using var doc = JsonDocument.Parse(body);
                return Search(doc.RootElement);
            }
            catch (JsonException)
            {
                return null;
            }
        }
        public async Task<BaseResponse<string>> Register(RegisterDTO dto)
        {
            var response = await _http.PostAsJsonAsync("https://bokargiu.com.br/api/User", dto);
            return new BaseResponse<string>()
            {
                StatusCode = (int)response.StatusCode,
                Message = response.IsSuccessStatusCode ? string.Empty : await response.Content.ReadAsStringAsync()
            };
        }
        public string? GetUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                return null;

            return user.FindFirst(ClaimTypes.PrimarySid)?.Value
                ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("id")?.Value
                ?? user.FindFirst(ClaimTypes.Email)?.Value
                ?? user.FindFirst(ClaimTypes.Name)?.Value;
        }
        public async Task<BaseResponse<bool>> PermittedRole(int qtd, int?[]? vars = null)
        {
            var role = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value;

            switch (role)
            {
                case "Admin":
                    break;
                case "User":
                    if (qtd >= (vars?[0] ?? 5))
                        return new BaseResponse<bool>(){
                            StatusCode = StatusCodes.Status401Unauthorized,
                            Data = false
                        };
                    break;
                case "User_Basic":
                    if (qtd >= (vars?[1] ?? 15))
                        return new BaseResponse<bool>(){
                            StatusCode = StatusCodes.Status401Unauthorized,
                            Data = false
                        };
                    break;
                case "User_Plus":
                    if (qtd >= (vars?[2] ?? 50))
                        return new BaseResponse<bool>(){
                            StatusCode = StatusCodes.Status401Unauthorized,
                            Data = false
                        };
                    break;
                case "User_Unlimited":
                    break;
                default:
                    return new BaseResponse<bool>(){
                        StatusCode = StatusCodes.Status401Unauthorized,
                        Data = false
                    };
            }
            return new BaseResponse<bool>()
            {
                StatusCode = StatusCodes.Status200OK,
                Data = true
            };
        }
    }
}
