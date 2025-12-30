using StackExchange.Redis;
using System.Text.Json;

namespace Scorer.Services.Redis
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _database;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
        {
            _database = redis.GetDatabase();
            _logger = logger;
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(value);
                await _database.StringSetAsync(key, json, expiry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error setting Redis key {key}: {ex.Message}");
                throw;
            }
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var value = await _database.StringGetAsync(key);
                if (!value.HasValue) return default;

                return JsonSerializer.Deserialize<T>(value.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting Redis key {key}: {ex.Message}");
                return default;
            }
        }

        public async Task DeleteAsync(string key)
        {
            try
            {
                await _database.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting Redis key {key}: {ex.Message}");
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                return await _database.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking Redis key {key}: {ex.Message}");
                return false;
            }
        }

        public async Task<List<T>> GetListAsync<T>(string key)
        {
            try
            {
                var values = await _database.ListRangeAsync(key);
                return values.Select(v => JsonSerializer.Deserialize<T>(v.ToString())).Where(x => x != null).Cast<T>().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting Redis list {key}: {ex.Message}");
                return new List<T>();
            }
        }

        public async Task AddToListAsync<T>(string key, T item)
        {
            try
            {
                var json = JsonSerializer.Serialize(item);
                await _database.ListRightPushAsync(key, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding to Redis list {key}: {ex.Message}");
                throw;
            }
        }
    }
}

