using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class Entity
{
    public OrganizationDataScope OrganizationScope { get; }
    public bool OrganizationScopeRestricted => OrganizationScope.IsRestricted;
    public int[] AllowedOrganizationIds => OrganizationScope.OrganizationIds;
    public string ScopeActor => OrganizationScope.Actor;
    public string ScopeUserName => OrganizationScope.UserName;
    public string ScopeUserId => OrganizationScope.UserId;
    public DbSet<OrganizationDocumentSubject> OrganizationDocumentSubjects { get; set; }
    public DbSet<IdentityUserOrganizationAccess> IdentityUserOrganizationAccess { get; set; }

    public async Task LoadOrganizationScopeAsync(string userId, CancellationToken ct = default)
    {
        var grants = await IdentityUserOrganizationAccess.AsNoTracking().Where(a => a.IdentityUserId == userId)
            .Select(a => new { a.OrganizationId, a.Organization.Status, a.Organization.ParentOrg }).ToListAsync(ct);
        OrganizationScope.UserId = userId;
        OrganizationScope.IsRestricted = grants.Count > 0;
        OrganizationScope.OrganizationIds = grants.Where(a => a.Status == true && a.ParentOrg == null).Select(a => a.OrganizationId).ToArray();
    }

    private void ConfigureOrganizationScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationDocumentSubject>().HasNoKey().ToView("vw_OrganizationDocumentSubject");
        modelBuilder.Entity<IdentityUserOrganizationAccess>(entity =>
        {
            entity.HasIndex(x => new { x.IdentityUserId, x.OrganizationId }).IsUnique();
            entity.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmployeeInfo>().HasQueryFilter(e => !OrganizationScopeRestricted
            || MotherOrg.Any(o => o.OrgId == e.LastMotherUnit && AllowedOrganizationIds.Contains(o.ParentOrg ?? o.OrgId)));
        modelBuilder.Entity<UserNotification>().HasQueryFilter(n => !OrganizationScopeRestricted
            || (n.Type != "noteSheetApproval" && n.Type != "movementGenerated" && n.Type != "leaveApproval" && n.Type != "leaveReturn")
            || (OrganizationDocumentSubjects.Any(s => s.DocumentId == n.SourceId
                    && s.DocumentType == (n.Type == "noteSheetApproval" ? "NoteSheetInfo" : n.Type == "movementGenerated" ? "MovementInfo" : "LeaveApplication"))
                && !OrganizationDocumentSubjects.Any(s => s.DocumentId == n.SourceId
                    && s.DocumentType == (n.Type == "noteSheetApproval" ? "NoteSheetInfo" : n.Type == "movementGenerated" ? "MovementInfo" : "LeaveApplication")
                    && !EmployeeInfo.Any(e => e.EmployeeID == s.SubjectEmployeeId))));

        var masters = new[] { typeof(NoteSheetInfo), typeof(MovementInfo), typeof(PostingOrderMaster), typeof(DraftPostingMaster),
            typeof(DraftInterPostingMaster), typeof(DraftPostingList), typeof(DraftPostingNoteSheet), typeof(GeneralNotesheetOfficeOrder), typeof(FileInformation) };

        // Apply the same owning-employee boundary to all mapped employee tables and views.
        // Context properties (not captured ID lists) keep EF's cached model safe across requests.
        foreach (var entity in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (entity.ClrType == typeof(EmployeeInfo) || masters.Contains(entity.ClrType)) continue;
            var property = new[] { "EmployeeID", "EmployeeId", "ApplicantEmployeeId", "MatchedEmployeeId" }
                .Select(entity.FindProperty).FirstOrDefault(p => p?.ClrType == typeof(int) || p?.ClrType == typeof(int?));
            if (property == null) continue;
            typeof(Entity).GetMethod(nameof(AddEmployeeScopeFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                .MakeGenericMethod(entity.ClrType).Invoke(this, [modelBuilder, property.Name, property.ClrType == typeof(int?)]);
        }

        foreach (var entity in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (entity.ClrType == typeof(OrganizationDocumentSubject)) continue;
            var master = masters.Contains(entity.ClrType);
            var key = master ? entity.FindPrimaryKey()?.Properties.SingleOrDefault() : null;
            var documentType = master ? entity.ClrType.Name : null;
            if (!master)
                foreach (var link in new[] { ("NoteSheetId", "NoteSheetInfo"), ("MovementId", "MovementInfo"), ("PostingOrderMasterId", "PostingOrderMaster"),
                    ("LeaveApplicationId", "LeaveApplication"), ("ExBdLeaveApplicationId", "ExBdLeaveApplication"),
                    ("DraftPostingMasterId", "DraftPostingMaster"), ("DraftInterPostingMasterId", "DraftInterPostingMaster"),
                    ("DraftPostingListId", "DraftPostingList"), ("DraftPostingNoteSheetId", "DraftPostingNoteSheet") })
                    if (entity.FindProperty(link.Item1) is { } linked) { key = linked; documentType = link.Item2; break; }
            if (key == null) continue;
            var owner = entity.FindProperty("CreatedBy")?.ClrType == typeof(string) ? "CreatedBy" : null;
            typeof(Entity).GetMethod(nameof(AddDocumentScopeFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                .MakeGenericMethod(entity.ClrType).Invoke(this, [modelBuilder, key.Name, documentType, key.ClrType == typeof(int?), owner]);
        }
    }

    private void AddDocumentScopeFilter<T>(ModelBuilder modelBuilder, string key, string documentType, bool nullable, string owner) where T : class
    {
        // int and int? keys can both be represented by EF.Property<int?> for comparison.
        Expression<Func<T, bool>> filter = row => !OrganizationScopeRestricted
            || (OrganizationDocumentSubjects.Any(s => s.DocumentType == documentType && s.DocumentId == EF.Property<int?>(row, key))
                && !OrganizationDocumentSubjects.Any(s => s.DocumentType == documentType && s.DocumentId == EF.Property<int?>(row, key)
                    && !EmployeeInfo.Any(e => e.EmployeeID == s.SubjectEmployeeId)))
            || (owner != null && !OrganizationDocumentSubjects.Any(s => s.DocumentType == documentType && s.DocumentId == EF.Property<int?>(row, key))
                && ((!string.IsNullOrEmpty(ScopeActor) && EF.Property<string>(row, owner) == ScopeActor)
                    || (!string.IsNullOrEmpty(ScopeUserName) && EF.Property<string>(row, owner) == ScopeUserName)
                    || (!string.IsNullOrEmpty(ScopeUserId) && EF.Property<string>(row, owner) == ScopeUserId)));
        var existing = modelBuilder.Entity<T>().Metadata.GetQueryFilter();
        if (existing != null)
        {
            var body = new ScopeParameterReplacer(existing.Parameters[0], filter.Parameters[0]).Visit(existing.Body)!;
            filter = Expression.Lambda<Func<T, bool>>(Expression.AndAlso(body, filter.Body), filter.Parameters);
        }
        modelBuilder.Entity<T>().HasQueryFilter(filter);
    }

    private void AddEmployeeScopeFilter<T>(ModelBuilder modelBuilder, string property, bool nullable) where T : class
    {
        Expression<Func<T, bool>> filter = nullable
            ? row => !OrganizationScopeRestricted || EmployeeInfo.Any(e => e.EmployeeID == EF.Property<int?>(row, property))
            : row => !OrganizationScopeRestricted || EmployeeInfo.Any(e => e.EmployeeID == EF.Property<int>(row, property));
        modelBuilder.Entity<T>().HasQueryFilter(filter);
    }

    private async Task ValidateOrganizationWritesAsync(CancellationToken ct)
    {
        if (!OrganizationScopeRestricted) return;
        foreach (var entry in ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList())
        {
            if (entry.Metadata.GetQueryFilter() == null) continue;
            if (entry.State != EntityState.Added)
            {
                var visible = await (Task<bool>)typeof(Entity).GetMethod(nameof(IsStoredRowVisibleAsync), BindingFlags.NonPublic | BindingFlags.Instance)!
                    .MakeGenericMethod(entry.Metadata.ClrType).Invoke(this, [entry, ct])!;
                if (!visible) throw new OrganizationScopeViolationException();
            }
            if (entry.State == EntityState.Deleted) continue;
            if (entry.Entity is MovementInfo movement && !string.IsNullOrWhiteSpace(movement.EmployeeIds))
            {
                int[] ids;
                try { ids = System.Text.Json.JsonSerializer.Deserialize<int[]>(movement.EmployeeIds)?.Distinct().ToArray() ?? []; }
                catch (System.Text.Json.JsonException) { throw new OrganizationScopeViolationException(); }
                if (await EmployeeInfo.CountAsync(e => ids.Contains(e.EmployeeID), ct) != ids.Length)
                    throw new OrganizationScopeViolationException();
            }
            if (entry.Entity is EmployeeInfo employee)
            {
                if (!await MotherOrg.AnyAsync(o => o.OrgId == employee.LastMotherUnit && AllowedOrganizationIds.Contains(o.ParentOrg ?? o.OrgId), ct))
                    throw new OrganizationScopeViolationException();
                continue;
            }
            var owner = new[] { "EmployeeID", "EmployeeId", "ApplicantEmployeeId", "MatchedEmployeeId" }
                .Select(entry.Metadata.FindProperty).FirstOrDefault(p => p?.ClrType == typeof(int) || p?.ClrType == typeof(int?));
            if (owner != null)
            {
                var id = entry.Property(owner.Name).CurrentValue as int?;
                var pending = ChangeTracker.Entries<EmployeeInfo>().Any(e => e.State == EntityState.Added && e.Entity.EmployeeID == id);
                if (!(entry.Entity is NoteSheetInfo && id == null) && !pending
                    && !await EmployeeInfo.AnyAsync(e => e.EmployeeID == id, ct)) throw new OrganizationScopeViolationException();
            }
            {
                foreach (var link in new[] { ("NoteSheetId", "NoteSheetInfo"), ("MovementId", "MovementInfo"), ("PostingOrderMasterId", "PostingOrderMaster"),
                    ("LeaveApplicationId", "LeaveApplication"), ("ExBdLeaveApplicationId", "ExBdLeaveApplication"),
                    ("DraftPostingMasterId", "DraftPostingMaster"), ("DraftInterPostingMasterId", "DraftInterPostingMaster"),
                    ("DraftPostingListId", "DraftPostingList"), ("DraftPostingNoteSheetId", "DraftPostingNoteSheet") })
                {
                    if (entry.Metadata.FindProperty(link.Item1) == null || entry.Metadata.ClrType.Name == link.Item2) continue;
                    var parentType = entry.Entity is NoteSheetInfo sheet && link.Item1 == "DraftPostingMasterId" && sheet.NoteSheetType == "InterPosting"
                        ? "DraftInterPostingMaster" : link.Item2;
                    var parentId = entry.Property(link.Item1).CurrentValue as int?;
                    if (parentId == null) continue;
                    var pendingParent = ChangeTracker.Entries().Any(e => e.State == EntityState.Added && e.Metadata.ClrType.Name == parentType
                        && e.Property(e.Metadata.FindPrimaryKey()!.Properties.Single().Name).CurrentValue as int? == parentId);
                    if (!pendingParent && !await CanReadParentAsync(parentType, parentId.Value, ct)) throw new OrganizationScopeViolationException();
                }
            }
        }
    }

    private Task<bool> CanReadParentAsync(string type, int id, CancellationToken ct) => type switch
    {
        "NoteSheetInfo" => NoteSheetInfo.AnyAsync(x => x.NoteSheetId == id, ct),
        "MovementInfo" => MovementInfo.AnyAsync(x => x.MovementId == id, ct),
        "PostingOrderMaster" => PostingOrderMaster.AnyAsync(x => x.Id == id, ct),
        "LeaveApplication" => LeaveApplication.AnyAsync(x => x.LeaveApplicationId == id, ct),
        "ExBdLeaveApplication" => ExBdLeaveApplication.AnyAsync(x => x.ExBdLeaveApplicationId == id, ct),
        "DraftPostingMaster" => DraftPostingMaster.AnyAsync(x => x.Id == id, ct),
        "DraftInterPostingMaster" => DraftInterPostingMaster.AnyAsync(x => x.Id == id, ct),
        "DraftPostingList" => DraftPostingList.AnyAsync(x => x.Id == id, ct),
        "DraftPostingNoteSheet" => DraftPostingNoteSheet.AnyAsync(x => x.Id == id, ct),
        _ => Task.FromResult(false)
    };

    private sealed class ScopeParameterReplacer(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : base.VisitParameter(node);
    }

    private Task<bool> IsStoredRowVisibleAsync<T>(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, CancellationToken ct) where T : class
    {
        var row = Expression.Parameter(typeof(T), "row");
        Expression predicate = Expression.Constant(true);
        foreach (var key in entry.Metadata.FindPrimaryKey()!.Properties)
            predicate = Expression.AndAlso(predicate, Expression.Equal(Expression.Property(row, key.Name),
                Expression.Constant(entry.Property(key.Name).OriginalValue, key.ClrType)));
        return Set<T>().AsNoTracking().AnyAsync(Expression.Lambda<Func<T, bool>>(predicate, row), ct);
    }
}

public sealed class OrganizationScopeViolationException : UnauthorizedAccessException
{
    public OrganizationScopeViolationException() : base("The employee or record is outside your organization scope.") { }
}
