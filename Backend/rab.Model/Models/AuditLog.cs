using System;

namespace rab.Models
{
    /// <summary>
    /// Single immutable CRUD audit record. One row is written per audited entity
    /// per <see cref="Microsoft.EntityFrameworkCore.DbContext.SaveChanges()"/> change,
    /// inside the SAME transaction as the business data (see AUDIT-README.md).
    ///
    /// NOTE: This pipeline (Audit.NET on the SaveChanges interceptor) can only see
    /// changes that flow through EF Core change tracking. Raw SQL, stored procedures,
    /// views and ExecuteUpdate/ExecuteDelete bypass it and are NOT captured here.
    /// // TODO: temporal tables for raw-SQL-touched tables
    /// </summary>
    public class AuditLog
    {
        public long Id { get; set; }

        /// <summary>Source table name (raw EF table name).</summary>
        public string TableName { get; set; }

        /// <summary>Created | Updated | Deleted.</summary>
        public string Action { get; set; }

        /// <summary>Primary key value(s) as JSON.</summary>
        public string KeyValues { get; set; }

        /// <summary>Changed columns' old values as JSON. Null on Create.</summary>
        public string OldValues { get; set; }

        /// <summary>Changed columns' new values as JSON. Null on Delete.</summary>
        public string NewValues { get; set; }

        /// <summary>JSON array of changed column names.</summary>
        public string ChangedColumns { get; set; }

        /// <summary>JWT user id of the actor (null for system/anonymous paths).</summary>
        public string UserId { get; set; }

        /// <summary>JWT user name of the actor.</summary>
        public string UserName { get; set; }

        public DateTime TimestampUtc { get; set; }
    }
}
