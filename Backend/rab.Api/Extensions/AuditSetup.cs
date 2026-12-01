using System.Reflection;
using System.Text.Json;
using Audit.Core;
using Audit.EntityFramework;
using Microsoft.AspNetCore.Http;
using rab.Api.Services;
using rab.Models;

namespace rab.Api.Extensions
{
    /// <summary>
    /// One-time Audit.NET configuration for CRUD audit logging.
    ///
    /// Design decisions (per spec):
    ///  - Every audited <see cref="Microsoft.EntityFrameworkCore.DbContext.SaveChanges()"/>
    ///    change writes ONE <see cref="AuditLog"/> row into the SAME DbContext, so it commits
    ///    in the same transaction as the business data (durability over speed - NOT
    ///    fire-and-forget). This is the EntityFramework data provider's default behaviour.
    ///  - On Update, OldValues/NewValues contain ONLY changed columns; ChangedColumns lists them.
    ///  - Action is mapped Insert/Update/Delete -> Created/Updated/Deleted.
    ///  - UserId/UserName come from the current JWT principal via a captured
    ///    <see cref="IHttpContextAccessor"/> (same resolution as the scoped <see cref="ICurrentUser"/>).
    ///  - Exclusions: the AuditLog table itself, any entity/property marked [DoNotAudit],
    ///    and any sensitive-named column (password / passwordHash / token / secret).
    ///  - Suppression: <see cref="AuditSuppressor"/> turns auditing off for bulk/ETL paths.
    ///
    /// LIMITATION: This sits on the EF Core SaveChanges pipeline and therefore CANNOT see
    /// changes made by raw SQL, stored procedures, views, or ExecuteUpdate/ExecuteDelete.
    /// Those tables should use SQL Server temporal tables instead.
    /// // TODO: temporal tables for raw-SQL-touched tables
    /// </summary>
    public static class AuditSetup
    {
        private static IHttpContextAccessor _httpContextAccessor;

        // Case-insensitive substrings that mark a column as sensitive and never to be audited.
        private static readonly string[] SensitiveColumnMarkers =
        {
            "password", "passwordhash", "token", "secret"
        };

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            WriteIndented = false,
            // Audit values are arbitrary scalars/dates; keep serialization defensive.
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
        };

        // Per-entity-type cache of property names carrying [DoNotAudit].
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<System.Type, HashSet<string>> _ignoredPropsCache = new();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<System.Type, bool> _typeExcludedCache = new();

        public static void ConfigureAuditing(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            Audit.Core.Configuration.Setup()
                .UseEntityFramework(ef => ef
                    .AuditTypeMapper(_ => typeof(AuditLog))
                    .AuditEntityAction<AuditLog>((evt, entry, auditLog) => MapAuditRow(entry, auditLog))
                    // We populate AuditLog ourselves; do not let Audit.NET auto-copy properties.
                    .IgnoreMatchedProperties(true));
        }

        /// <summary>
        /// Builds one AuditLog row from an EF change entry. Returns false to skip the row
        /// entirely (excluded entity, suppressed path, or an update whose only changes were
        /// sensitive/ignored columns).
        /// </summary>
        private static bool MapAuditRow(EventEntry entry, AuditLog auditLog)
        {
            // Bulk/ETL suppression - highest priority.
            if (AuditSuppressor.IsSuppressed) return false;

            // Never audit the audit table (prevents recursion).
            if (string.Equals(entry.Table, nameof(AuditLog), System.StringComparison.OrdinalIgnoreCase))
                return false;

            // TEMP: do not audit note-sheet generation tables. The audit row was written in the
            // SAME transaction as the generate, so any lock on AuditLog stalled the whole save.
            // Skipping them keeps NoteSheet/PostingOrder generation off the AuditLog write path.
            // Remove this block to restore auditing for these tables.
            if (string.Equals(entry.Table, nameof(NoteSheetInfo), System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(entry.Table, nameof(NoteSheetNumberConfig), System.StringComparison.OrdinalIgnoreCase))
                return false;

            // [DoNotAudit] entity-level exclusion.
            var clrType = entry.GetEntry()?.Entity?.GetType();
            if (clrType != null && IsTypeExcluded(clrType)) return false;

            var ignoredProps = clrType != null ? GetIgnoredProps(clrType) : new HashSet<string>();

            bool IsAuditable(string column) =>
                !IsSensitive(column) && !ignoredProps.Contains(column);

            auditLog.TableName = entry.Table;
            auditLog.KeyValues = Serialize(entry.PrimaryKey);
            auditLog.TimestampUtc = System.DateTime.UtcNow;

            var (userId, userName) = ResolveUser();
            auditLog.UserId = userId;
            auditLog.UserName = userName;

            switch (entry.Action)
            {
                case "Insert":
                    auditLog.Action = "Created";
                    var created = Filter(entry.ColumnValues, IsAuditable);
                    auditLog.OldValues = null;
                    auditLog.NewValues = Serialize(created);
                    auditLog.ChangedColumns = Serialize(created.Keys);
                    break;

                case "Update":
                    auditLog.Action = "Updated";
                    var changes = entry.Changes?
                        .Where(c => IsAuditable(c.ColumnName))
                        .ToList() ?? new List<EventEntryChange>();
                    // Only sensitive/ignored columns changed -> nothing meaningful to record.
                    if (changes.Count == 0) return false;
                    auditLog.OldValues = Serialize(changes.ToDictionary(c => c.ColumnName, c => c.OriginalValue));
                    auditLog.NewValues = Serialize(changes.ToDictionary(c => c.ColumnName, c => c.NewValue));
                    auditLog.ChangedColumns = Serialize(changes.Select(c => c.ColumnName));
                    break;

                case "Delete":
                    auditLog.Action = "Deleted";
                    var deleted = Filter(entry.ColumnValues, IsAuditable);
                    auditLog.OldValues = Serialize(deleted);
                    auditLog.NewValues = null;
                    auditLog.ChangedColumns = null;
                    break;

                default:
                    return false;
            }

            return true;
        }

        private static (string userId, string userName) ResolveUser()
        {
            var principal = _httpContextAccessor?.HttpContext?.User;
            return (CurrentUser.ResolveUserId(principal), CurrentUser.ResolveUserName(principal));
        }

        private static bool IsSensitive(string column)
        {
            if (string.IsNullOrEmpty(column)) return false;
            foreach (var marker in SensitiveColumnMarkers)
                if (column.Contains(marker, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static bool IsTypeExcluded(System.Type type) =>
            _typeExcludedCache.GetOrAdd(type, t => t.GetCustomAttribute<DoNotAuditAttribute>() != null);

        private static HashSet<string> GetIgnoredProps(System.Type type) =>
            _ignoredPropsCache.GetOrAdd(type, t => t
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<DoNotAuditAttribute>() != null)
                .Select(p => p.Name)
                .ToHashSet(System.StringComparer.OrdinalIgnoreCase));

        private static Dictionary<string, object> Filter(
            IDictionary<string, object> values, System.Func<string, bool> keep)
        {
            var result = new Dictionary<string, object>();
            if (values == null) return result;
            foreach (var kv in values)
                if (keep(kv.Key))
                    result[kv.Key] = kv.Value;
            return result;
        }

        private static string Serialize(object value)
        {
            if (value == null) return null;
            try { return JsonSerializer.Serialize(value, JsonOpts); }
            catch { return JsonSerializer.Serialize(value?.ToString()); }
        }
    }
}
