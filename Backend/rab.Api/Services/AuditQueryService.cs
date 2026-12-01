using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace rab.Api.Services
{
    public interface IAuditQueryService
    {
        Task<PagedResult<AuditLogDto>> QueryAsync(AuditLogQuery query, CancellationToken ct = default);

        /// <summary>Distinct table names present in the log - powers the filter dropdown.</summary>
        Task<List<string>> GetTableNamesAsync(CancellationToken ct = default);
    }

    /// <summary>
    /// Read-only, filtered + paginated access to the AuditLog table. Newest first.
    /// </summary>
    public sealed class AuditQueryService : IAuditQueryService
    {
        private readonly Entity _db;

        public AuditQueryService(Entity db) => _db = db;

        public async Task<PagedResult<AuditLogDto>> QueryAsync(AuditLogQuery query, CancellationToken ct = default)
        {
            query ??= new AuditLogQuery();
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize is < 1 or > 200 ? 20 : query.PageSize;

            var q = _db.AuditLog.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.TableName))
                q = q.Where(a => a.TableName == query.TableName);
            if (!string.IsNullOrWhiteSpace(query.Action))
                q = q.Where(a => a.Action == query.Action);
            if (!string.IsNullOrWhiteSpace(query.UserId))
                q = q.Where(a => a.UserId == query.UserId);
            if (!string.IsNullOrWhiteSpace(query.UserName))
                q = q.Where(a => a.UserName.Contains(query.UserName));
            if (query.FromUtc.HasValue)
                q = q.Where(a => a.TimestampUtc >= query.FromUtc.Value);
            if (query.ToUtc.HasValue)
                q = q.Where(a => a.TimestampUtc <= query.ToUtc.Value);

            var total = await q.CountAsync(ct);

            var items = await q
                .OrderByDescending(a => a.TimestampUtc)
                .ThenByDescending(a => a.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    TableName = a.TableName,
                    Action = a.Action,
                    KeyValues = a.KeyValues,
                    OldValues = a.OldValues,
                    NewValues = a.NewValues,
                    ChangedColumns = a.ChangedColumns,
                    UserId = a.UserId,
                    UserName = a.UserName,
                    TimestampUtc = a.TimestampUtc
                })
                .ToListAsync(ct);

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public Task<List<string>> GetTableNamesAsync(CancellationToken ct = default) =>
            _db.AuditLog.AsNoTracking()
                .Select(a => a.TableName)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync(ct);
    }
}
