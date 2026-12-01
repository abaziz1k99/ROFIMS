using System;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>Typed filter + pagination for GET audit queries.</summary>
    public class AuditLogQuery
    {
        public string TableName { get; set; }
        public string Action { get; set; }   // Created | Updated | Deleted
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime? FromUtc { get; set; }
        public DateTime? ToUtc { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    /// <summary>One audit row as returned to the client.</summary>
    public class AuditLogDto
    {
        public long Id { get; set; }
        public string TableName { get; set; }
        public string Action { get; set; }
        public string KeyValues { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string ChangedColumns { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime TimestampUtc { get; set; }
    }

    /// <summary>Generic paged envelope for list endpoints.</summary>
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = new List<T>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
