using Encurtador_Url.Server.Models;

namespace Encurtador_Url.Server.Services.UrlServices
{
    public interface IUrlService
    {
        public Task<Url> shorten(string url, string userId);
        public Task<Url?> get(string code);
        public Task<Url?> getByUser(string url, string userId);
        public Task<int> countByUser(string userId);
        public Task<List<Url>> getAllByUser(string userId);
        public Task<bool> delete(string code, string userId);
    }
}
