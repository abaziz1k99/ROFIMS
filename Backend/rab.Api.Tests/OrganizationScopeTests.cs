using Data;
using Identity.Models;
using Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using rab.Api.Services;
using rab.Models;
using Xunit;

namespace rab.Api.Tests;

public class OrganizationScopeTests
{
    [Fact]
    public void ScopedQueriesFilterEmployeesAndChildViewsInSqlAndDoNotCacheAnotherUsersScope()
    {
        var options = new DbContextOptionsBuilder<Entity>().UseSqlServer("Server=.;Database=rofims;Integrated Security=True;Encrypt=False").Options;
        using var all = new Entity(options);
        using var restricted = new Entity(options, new OrganizationDataScope { IsRestricted = true, OrganizationIds = [12, 34] });
        var sql = restricted.EmployeeInfo.ToQueryString();
        Assert.Contains("LastMotherUnit", sql);
        Assert.Contains("ParentOrg", sql);
        Assert.Contains("12", sql);
        Assert.Contains("EXISTS", restricted.AddressInfo.ToQueryString());
        Assert.Contains("EXISTS", restricted.VwEmployeeServiceOverview.ToQueryString());
        Assert.Contains("vw_OrganizationDocumentSubject", restricted.NoteSheetInfo.ToQueryString());
        Assert.Contains("vw_OrganizationDocumentSubject", restricted.FileInformation.ToQueryString());
        Assert.NotEqual(all.EmployeeInfo.ToQueryString(), restricted.EmployeeInfo.ToQueryString());
        using var denied = new Entity(options, new OrganizationDataScope { IsRestricted = true, OrganizationIds = [] });
        Assert.NotEqual(all.EmployeeInfo.ToQueryString(), denied.EmployeeInfo.ToQueryString());
        foreach (var entity in restricted.Model.GetEntityTypes().Where(e => e.GetQueryFilter() != null))
            typeof(OrganizationScopeTests).GetMethod(nameof(VerifySql), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .MakeGenericMethod(entity.ClrType).Invoke(null, [restricted]);
    }

    private static void VerifySql<T>(Entity db) where T : class => Assert.Contains("SELECT", db.Set<T>().ToQueryString());

    [SqlServerFact]
    public async Task ScopePersistenceAndEmployeeFiltersAreAtomicAndFailClosed()
    {
        var connection = Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB");
        await using var identity = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connection).Options);
        await using var transaction = await identity.Database.BeginTransactionAsync();
        var options = new DbContextOptionsBuilder<Entity>().UseSqlServer(identity.Database.GetDbConnection()).Options;
        var scope = new OrganizationDataScope();
        await using var db = new Entity(options, scope);
        await db.Database.UseTransactionAsync(transaction.GetDbTransaction());
        var service = new OrganizationScopeService(identity, new UserIpConnections());
        var rootA = Org("OrgScope-A");
        var rootB = Org("OrgScope-B");
        db.MotherOrg.AddRange(rootA, rootB);
        await db.SaveChangesAsync();
        var unitA = Org("OrgScope-A-child"); unitA.ParentOrg = rootA.OrgId;
        var unitB = Org("OrgScope-B-child"); unitB.ParentOrg = rootB.OrgId;
        db.MotherOrg.AddRange(unitA, unitB);
        await db.SaveChangesAsync();
        var employeeA = Employee(unitA.OrgId, rootB.OrgId); // OrgId disagrees intentionally: LastMotherUnit is authoritative.
        var employeeB = Employee(unitB.OrgId, rootA.OrgId);
        db.EmployeeInfo.AddRange(employeeA, employeeB);
        await db.SaveChangesAsync();
        var ownSheet = Sheet(employeeA.EmployeeID);
        ownSheet.EmployeeId = null; // A multi-member notesheet need not have a single subject employee.
        var mixedSheet = Sheet(employeeA.EmployeeID);
        db.NoteSheetInfo.AddRange(ownSheet, mixedSheet);
        await db.SaveChangesAsync();
        db.NoteSheetReferenceEmployee.AddRange(Member(ownSheet.NoteSheetId, employeeA.EmployeeID),
            Member(mixedSheet.NoteSheetId, employeeA.EmployeeID), Member(mixedSheet.NoteSheetId, employeeB.EmployeeID));
        await db.SaveChangesAsync();
        var user = new ApplicationUser { UserName = "org-scope-" + Guid.NewGuid().ToString("N"), RoleName = "Admin", SecurityStamp = Guid.NewGuid().ToString() };
        identity.Users.Add(user);
        user.OrganizationAccesses.Add(OrganizationScopeService.NewGrant(user.Id, rootA.OrgId, "scope-test"));
        await identity.SaveChangesAsync();
        var saved = await service.GetAsync(user.Id);
        Assert.Equal("specific", saved.OrganizationMode);
        Assert.Equal(new[] { rootA.OrgId }, saved.OrganizationIds);
        Assert.NotNull(await service.ValidateAsync("specific", [], user.Id, null));
        Assert.NotNull(await service.ValidateAsync("specific", [unitA.OrgId], user.Id, null));
        Assert.NotNull(await service.ValidateAsync("all", [], user.Id, user.Id));
        Assert.Null(await service.ValidateAsync("specific", [rootA.OrgId], user.Id, user.Id));
        await service.LoadAsync(user.Id, scope);
        Assert.True(scope.IsRestricted);
        Assert.True(await db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeA.EmployeeID));
        Assert.False(await db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeB.EmployeeID));

        Assert.True(await db.NoteSheetInfo.AnyAsync(n => n.NoteSheetId == ownSheet.NoteSheetId));
        Assert.False(await db.NoteSheetInfo.AnyAsync(n => n.NoteSheetId == mixedSheet.NoteSheetId));
        Assert.False(await db.NoteSheetReferenceEmployee.AnyAsync(n => n.NoteSheetId == mixedSheet.NoteSheetId));
        Assert.False(await db.EmployeeInfo.Where(e => e.LastMotherUnit == unitB.OrgId).AnyAsync());

        ownSheet.Subject = "Accessible multi-member notesheet";
        await db.SaveChangesAsync();

        // A detached update cannot move an invisible employee into the caller's organization.
        db.ChangeTracker.Clear();
        db.EmployeeInfo.Attach(new EmployeeInfo { EmployeeID = employeeB.EmployeeID, LastMotherUnit = unitA.OrgId });
        db.Entry(db.EmployeeInfo.Local.Single()).Property(e => e.LastMotherUnit).IsModified = true;
        await Assert.ThrowsAsync<OrganizationScopeViolationException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();

        rootA.Status = false;
        identity.MotherOrganizations.Update(rootA);
        await identity.SaveChangesAsync();
        await service.LoadAsync(user.Id, scope);
        Assert.True(scope.IsRestricted);
        Assert.Empty(scope.OrganizationIds);
        Assert.False(await db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeA.EmployeeID));

        await service.StageAsync(user, "all", [], "scope-test");
        await identity.SaveChangesAsync();
        await service.LoadAsync(user.Id, scope);
        Assert.False(scope.IsRestricted);
        Assert.True(await db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeB.EmployeeID));
        await transaction.RollbackAsync();
    }

    [SqlServerFact]
    public async Task FailedGrantInsertDoesNotLeaveAnUnrestrictedNewUser()
    {
        var connection = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB"))
            { MultipleActiveResultSets = false }.ConnectionString;
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connection).Options);
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ApplicationUser { UserName = "org-scope-atomic-" + Guid.NewGuid().ToString("N"), RoleName = "Admin" };
        db.Users.Add(user);
        user.OrganizationAccesses.Add(OrganizationScopeService.NewGrant(user.Id, -1, "scope-test"));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.False(await db.Users.AsNoTracking().AnyAsync(u => u.Id == user.Id));
        await transaction.RollbackAsync();
    }

    private static NoteSheetInfo Sheet(int employeeId) => new()
    {
        EmployeeId = employeeId, InitiatorId = employeeId, NoteSheetNo = "ORG-SCOPE-" + Guid.NewGuid().ToString("N"),
        NoteSheetDate = DateOnly.FromDateTime(DateTime.Today), CreatedBy = "scope-test", LastUpdatedBy = "scope-test",
        CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow
    };
    private static NoteSheetReferenceEmployee Member(int sheetId, int employeeId) => new()
    {
        NoteSheetId = sheetId, EmployeeId = employeeId, CreatedBy = "scope-test", LastUpdatedBy = "scope-test",
        CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow
    };

    private static MotherOrg Org(string name) => new()
    {
        OrgNameEN = name, Status = true, CreatedBy = "scope-test", LastUpdatedBy = "scope-test",
        CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow
    };
    private static EmployeeInfo Employee(int unitId, int misleadingOrgId) => new()
    {
        LastMotherUnit = unitId, OrgId = misleadingOrgId, FullNameEN = "Organization Scope Test",
        CreatedBy = "scope-test", LastUpdatedBy = "scope-test", CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow,
        StatusDate = DateTimeOffset.UtcNow
    };
}
