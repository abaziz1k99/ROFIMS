using System;

namespace rab.Models
{
    /// <summary>
    /// Excludes an entity (class) or a single column (property) from CRUD audit logging.
    ///
    /// - On a class: no audit rows are ever written for that entity type.
    /// - On a property: that column is stripped from OldValues / NewValues / ChangedColumns.
    ///
    /// This is the project-level "[DoNotAudit]" mechanism the audit pipeline honours
    /// (see <c>AuditSetup</c>). The AuditLog table itself is always excluded regardless
    /// of this attribute, to avoid recursive self-auditing.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public sealed class DoNotAuditAttribute : Attribute
    {
    }
}
