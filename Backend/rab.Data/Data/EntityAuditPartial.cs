using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity - CRUD audit logging table.
///
/// The audit row is written by the Audit.NET SaveChanges interceptor into THIS same
/// DbContext, so it commits in the same transaction as the business change.
///
/// Index policy (mandatory): ONLY two indexes are created on AuditLog. Over-indexing
/// the audit table is the main write-path performance killer, so do not add more.
///   1. (TableName, TimestampUtc DESC) - the primary "show this table's recent history" query.
///   2. (UserId)                       - the "what did this user do" query.
/// </summary>
public partial class Entity
{
    public virtual DbSet<AuditLog> AuditLog { get; set; }

    /// <summary>
    /// Called from <c>OnModelCreatingPartial</c> (see EntityPostingPartial.cs) so the
    /// scaffolded single-partial-method contract is preserved.
    /// </summary>
    private void ConfigureAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.TableName).HasMaxLength(256);
            entity.Property(e => e.Action).HasMaxLength(16);
            entity.Property(e => e.UserId).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);
            entity.Property(e => e.TimestampUtc).HasDefaultValueSql("(sysutcdatetime())");

            // ONLY these two indexes - see class summary.
            entity.HasIndex(e => new { e.TableName, e.TimestampUtc }, "IX_AuditLog_Table_Timestamp")
                  .IsDescending(false, true);
            entity.HasIndex(e => e.UserId, "IX_AuditLog_UserId");
        });
    }
}
