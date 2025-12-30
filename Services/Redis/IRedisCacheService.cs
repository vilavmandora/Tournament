namespace Scorer.Services.Redis
{
    public interface IRedisCacheService
    {
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T?> GetAsync<T>(string key);
        Task DeleteAsync(string key);
        Task<bool> ExistsAsync(string key);
        Task<List<T>> GetListAsync<T>(string key);
        Task AddToListAsync<T>(string key, T item);
    }
}

