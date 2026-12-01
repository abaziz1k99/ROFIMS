using Data;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace rab.Api.Services;

/// <summary>Recipient checks are independent of the sender's request scope.</summary>
public sealed class OrganizationNotificationAccess(ApplicationDbContext identity, Entity data)
{
    public async Task<bool> CanReceiveAsync(string userId, string documentType, int documentId)
    {
        var saved = await identity.OrganizationAccesses.AsNoTracking().Where(a => a.IdentityUserId == userId)
            .Select(a => new { a.OrganizationId, a.Organization.Status, a.Organization.ParentOrg }).ToListAsync();
        if (saved.Count == 0) return true;
        var allowed = saved.Where(a => a.Status == true && a.ParentOrg == null).Select(a => a.OrganizationId).ToList();
        var subjects = data.OrganizationDocumentSubjects.Where(s => s.DocumentType == documentType && s.DocumentId == documentId);
        if (!await subjects.AnyAsync()) return false;
        // Ignore the sender's filter only here; apply the recipient's own explicit allowlist instead.
        return !await subjects.IgnoreQueryFilters().AnyAsync(s => !data.EmployeeInfo.IgnoreQueryFilters().Any(e => e.EmployeeID == s.SubjectEmployeeId
            && data.MotherOrg.Any(o => o.OrgId == e.LastMotherUnit && allowed.Contains(o.ParentOrg ?? o.OrgId))));
    }
}
