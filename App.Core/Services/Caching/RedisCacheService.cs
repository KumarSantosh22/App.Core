using App.Core.Utils;
using Microsoft.Extensions.Caching.Distributed;

namespace EnterpriseApp.Core.Utils.Services.Caching
{
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken = default)
        {
            var value = await _cache.GetStringAsync(
                key,
                cancellationToken);

            if (value is null)
                return default;

            return Serializer.Deserialize<T>(
                value);
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan? expiration = null,
            CancellationToken cancellationToken = default)
        {
            var json = Serializer.Serialize(value);

            var options = new DistributedCacheEntryOptions();

            if (expiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow =
                    expiration.Value;
            }

            await _cache.SetStringAsync(
                key,
                json,
                options,
                cancellationToken);
        }

        public Task RemoveAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            return _cache.RemoveAsync(
                key,
                cancellationToken);
        }
    }
}
