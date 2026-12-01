using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories
{
    public class IdentityUserMemberTypeAccessQuery : IIdentityUserMemberTypeAccessQuery
    {
        private readonly Entity _db;

        public IdentityUserMemberTypeAccessQuery(Entity db)
        {
            _db = db;
        }

        public async Task<List<int>> GetMemberTypeIdsByUserIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<int>();

            return await _db.IdentityUserMemberTypeAccess
                .AsNoTracking()
                .Where(a => a.IdentityUserId == userId)
                .Select(a => a.MemberTypeId)
                .ToListAsync();
        }

        public async Task<List<UserMemberTypeAccessDto>> GetAllByUserAsync()
        {
            var rows = await _db.IdentityUserMemberTypeAccess
                .AsNoTracking()
                .Join(_db.CommonCode.AsNoTracking(),
                    a => a.MemberTypeId,
                    c => c.CodeId,
                    (a, c) => new { a.IdentityUserId, a.MemberTypeId, CodeValueEN = c.CodeValueEN })
                .ToListAsync();

            return rows
                .GroupBy(r => r.IdentityUserId)
                .Select(g => new UserMemberTypeAccessDto
                {
                    UserId = g.Key,
                    MemberTypeIds = g.Select(x => x.MemberTypeId).ToList(),
                    MemberTypeNames = g.Select(x => x.CodeValueEN).Where(n => !string.IsNullOrEmpty(n)).ToList()
                })
                .ToList();
        }
    }
}
