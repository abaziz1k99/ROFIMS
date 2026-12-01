using Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using rab.Models;
using Redis;
using Repository;
using StackExchange.Redis;

namespace Repositories
{
    public class CommonCodeReposit : RepositoryBase<CommonCode>, ICommonCode, IDisposable
    {
        private static readonly TimeSpan DefaultCacheLifetime = TimeSpan.FromDays(1);
        private readonly IRedisCacheDataService redisCacheDataService;
        private readonly IDisposable redisDisposable;
        private readonly Entity db;

        public CommonCodeReposit(IServiceProvider provider, Entity dbContext) : base(provider)
        {
            try
            {
                //var configuration = provider.GetService<IConfiguration>();
                //var connectionString = configuration?.GetConnectionString("myredis")
                //    ?? configuration?["Redis:ConnectionString"]
                //    ?? configuration?.GetConnectionString("Redis");

                //if (!string.IsNullOrWhiteSpace(connectionString))
                //{
                //    var multiplexer = ConnectionMultiplexer.Connect(connectionString);
                //    var cacheService = new RedisCacheDataService(multiplexer);
                //    redisCacheDataService = cacheService;
                //    redisDisposable = cacheService;
                //}
                db = dbContext;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis initialization failed: {ex.Message}");
            }
        }

        public async Task<List<CommonCode>> GetCodesByTypesInRedis(string codeType, TimeSpan? cacheLifetime = null)
        {
            var normalizedType = NormalizeTypes(codeType);
            var cacheKey = normalizedType;

            //if (redisCacheDataService is not null)
            //{
            //    var cached = await redisCacheDataService.GetList<CommonCode>(cacheKey);
            //    if (cached is not null)
            //    {
            //        return cached;
            //    }
            //}

            var freshData = FindByCondition(code => code.CodeType== codeType).ToList();

            if (redisCacheDataService is not null && freshData.Count > 0)
            {
                var lifetime = cacheLifetime ?? DefaultCacheLifetime;
                await redisCacheDataService.SetListCacheValueAsync<CommonCode>(cacheKey, freshData, lifetime);
            }

            return freshData;
        }
        public async Task<IQueryable<CommonCode>> GetParentalInfo(int codeId)
        {
            try
            {
                var SQL = $@"EXEC dbo.usp_GetCommonCodeAncestors @CodeId = {codeId}";
                var ParentalCodes = await db.CommonCode.FromSqlRaw(SQL).ToListAsync();
                return ParentalCodes.AsQueryable();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static string NormalizeTypes(string codeTypes)
        {
            return codeTypes.ToUpper();
        }

        public void Dispose()
        {
            redisDisposable?.Dispose();
        }
    }
}
