using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity – makes the creation audit columns of EmployeeInfo
/// (CreatedBy / CreatedDate) immutable once the row exists.
///
/// Why this lives at the DbContext level: EmployeeInfo is updated from several
/// places (emp-basic-info, serving-member-entry, service-posting-entry, posting
/// / movement / RAB-ID side effects, …) and two of the generic repository
/// methods rewrite EVERY column of the row:
///   * <c>RepositoryBase.UpdateAsync</c>      – <c>db.Set&lt;T&gt;().Update(entity)</c>
///   * <c>RepositoryBase.SaveUpdateAsync</c>  – <c>Entry(existing).CurrentValues.SetValues(entity)</c>
/// Callers that post an incomplete payload (the basic-info screen never reloads
/// CreatedDate into its form, so it sends <c>new Date()</c>) therefore stamped
/// today's date over the original creation date.
///
/// Excluding the columns from the UPDATE statement here fixes every one of those
/// paths at once, instead of relying on each caller to send the right value.
/// Inserts are untouched, so the row still gets its CreatedDate on creation.
/// </summary>
public partial class Entity
{
    private void ProtectEmployeeCreatedAudit()
    {
        foreach (var entry in ChangeTracker.Entries<EmployeeInfo>())
        {
            if (entry.State != EntityState.Modified)
                continue;

            // IsModified = false drops the column from the SET clause, so the
            // value already in the table survives whatever the payload carried.
            entry.Property(e => e.CreatedDate).IsModified = false;
            entry.Property(e => e.CreatedBy).IsModified = false;
        }
    }
}
