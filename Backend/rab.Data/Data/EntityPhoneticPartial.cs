using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity – auto-populates EmployeeInfo.PhoneticKey from FullNameEN
/// on every save. This is the single chokepoint: every code path that goes
/// through this DbContext (create / update / bulk import) gets the key
/// computed consistently, regardless of which repository is used.
///
/// The same chokepoint also runs <c>ProtectEmployeeCreatedAudit</c>
/// (EntityCreatedAuditPartial.cs), which keeps CreatedBy/CreatedDate out of
/// UPDATE statements.
/// </summary>
public partial class Entity
{
    public override int SaveChanges()
    {
        return SaveChanges(true);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyEmployeeSaveRules();
        ValidateOrganizationWritesAsync(default).GetAwaiter().GetResult();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return SaveChangesAsync(true, cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyEmployeeSaveRules();
        await ValidateOrganizationWritesAsync(cancellationToken);
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>Everything that must happen to EmployeeInfo rows right before they hit the DB.</summary>
    private void ApplyEmployeeSaveRules()
    {
        StampEmployeePhoneticKey();
        ProtectEmployeeCreatedAudit();
    }

    private void StampEmployeePhoneticKey()
    {
        foreach (var entry in ChangeTracker.Entries<EmployeeInfo>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.PhoneticKey = NamePhoneticNormalizer.Normalize(entry.Entity.FullNameEN);
        }
    }
}
