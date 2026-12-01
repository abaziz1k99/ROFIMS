using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using rab.Models;


namespace Interfaces 
{
    public interface ICommonCode : IRepositoryBase<CommonCode>
    {
        Task<List<CommonCode>> GetCodesByTypesInRedis(string codeType, TimeSpan? cacheLifetime = null);
        Task<IQueryable<CommonCode>> GetParentalInfo(int codeId);
    }
}
