namespace Encurtador_Url.Server.Models
{
    public class BaseResponse<T>
    {
        public T? Data { get; set; } = default!;
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
