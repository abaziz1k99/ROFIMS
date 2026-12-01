using Controllers;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rab.Api.Services;
using rab.Models;
using System.Security.Claims;
using ViewModels;
using Xunit;

namespace rab.Api.Tests;

[CollectionDefinition("Employee lookup SQL", DisableParallelization = true)]
public class EmployeeLookupSqlCollection { }

[Collection("Employee lookup SQL")]
public class EmployeeLookupScopeTests
{
    [SqlServerFact]
    public async Task DirectIdsAndSearchRequireOrganizationMemberTypeAndUnitTogether()
    {
        var options = new DbContextOptionsBuilder<Entity>().UseSqlServer(Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB")).Options;
        var scope = new OrganizationDataScope { UserId = "lookup-scope-user" };
        await using var db = new Entity(options, scope);
        await using var transaction = await db.Database.BeginTransactionAsync();
        var orgA = new MotherOrg { OrgNameEN = "LookupScope-A", Status = true, CreatedBy = "scope-test", LastUpdatedBy = "scope-test", CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow };
        var orgB = new MotherOrg { OrgNameEN = "LookupScope-B", Status = true, CreatedBy = "scope-test", LastUpdatedBy = "scope-test", CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow };
        db.MotherOrg.AddRange(orgA, orgB);
        await db.SaveChangesAsync();
        var typeA = Code(orgA.OrgId, "EmployeeType"); var typeB = Code(orgA.OrgId, "EmployeeType");
        var unitA = Code(orgA.OrgId, "RabUnit"); var unitB = Code(orgA.OrgId, "RabUnit");
        db.CommonCode.AddRange(typeA, typeB, unitA, unitB);
        await db.SaveChangesAsync();
        var wing = Code(orgA.OrgId, "RabWing"); wing.ParentCodeId = unitA.CodeId;
        db.CommonCode.Add(wing); await db.SaveChangesAsync();
        var allowed = Employee(orgA.OrgId, typeA.CodeId);
        var wrongType = Employee(orgA.OrgId, typeB.CodeId);
        var wrongOrg = Employee(orgB.OrgId, typeA.CodeId);
        var wrongUnit = Employee(orgA.OrgId, typeA.CodeId);
        db.EmployeeInfo.AddRange(allowed, wrongType, wrongOrg, wrongUnit);
        await db.SaveChangesAsync();
        foreach (var employee in new[] { allowed, wrongType, wrongOrg, wrongUnit })
            db.PreviousRABServiceInfo.Add(new PreviousRABServiceInfo { EmployeeID = employee.EmployeeID, PreviousRABServiceID = 1,
                RABUnitCodeId = employee == wrongUnit ? unitB.CodeId : unitA.CodeId,
                RABWingCodeId = employee == wrongUnit ? null : wing.CodeId, IsCurrentlyActive = true,
                CreatedBy = "scope-test", LastUpdatedBy = "scope-test", CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync();
        scope.IsRestricted = true; scope.OrganizationIds = [orgA.OrgId];
        var types = new Types { Ids = [typeA.CodeId] };
        var units = new Units { Ids = [wing.CodeId] };
        var lookup = new EmployeeLookupScope(db, types, units);
        var controller = new EmployeeInfoController(null, null, null, null, null, null, null, db, lookup)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("Id", scope.UserId)], "test")) } }
        };
        var fixtureIds = new[] { allowed.EmployeeID, wrongType.EmployeeID, wrongOrg.EmployeeID, wrongUnit.EmployeeID };
        Assert.Equal(new[] { allowed.EmployeeID }, await (await controller.GetAll()).Where(e => fixtureIds.Contains(e.EmployeeID)).Select(e => e.EmployeeID).ToArrayAsync());
        foreach (var denied in new[] { wrongType, wrongOrg, wrongUnit })
        {
            Assert.Empty(await (await controller.GetFilteredByKeysAsyn(denied.EmployeeID)).ToListAsync());
            Assert.Empty(await (await controller.GetOnConditionAsyn(denied.EmployeeID)).ToListAsync());
            var search = await controller.SearchByIdAsyn(serviceId: denied.ServiceId, rabId: null, nid: null);
            if (denied == wrongOrg)
                Assert.Empty(Assert.IsType<List<EmployeeInfo>>(Assert.IsType<OkObjectResult>(search.Result).Value));
            else
                Assert.Equal(403, Assert.IsType<ObjectResult>(search.Result).StatusCode);
            Assert.IsType<NotFoundResult>((await controller.GetEmployeeSearchInfo(denied.EmployeeID)).Result);
        }
        var permittedSearch = await controller.SearchByIdAsyn(serviceId: allowed.ServiceId, rabId: null, nid: null);
        Assert.Single(Assert.IsType<List<EmployeeInfo>>(Assert.IsType<OkObjectResult>(permittedSearch.Result).Value));
        Assert.True(await lookup.CanReadAsync(allowed.EmployeeID));
        types.Ids = [];
        Assert.False(await lookup.CanReadAsync(allowed.EmployeeID));
        types.Ids = [typeA.CodeId]; units.Ids = [];
        Assert.True(await lookup.CanReadAsync(wrongUnit.EmployeeID)); // All units retains member/organization checks.
        Assert.False(await lookup.CanReadAsync(wrongOrg.EmployeeID));
        Assert.False(await (await lookup.ApplyAsync(db.EmployeeInfo, null)).AnyAsync());
        await transaction.RollbackAsync();
    }

    private static CommonCode Code(int orgId, string type) => new() { OrgId = orgId, CodeType = type, CodeValueEN = "LookupScope-" + Guid.NewGuid().ToString("N"), Status = true };
    private static EmployeeInfo Employee(int orgId, int type) => new() {
        LastMotherUnit = orgId, OrgId = orgId, MemberType = type, PostingStatus = PostingStatus.Servings,
        FullNameEN = "Lookup Scope Test", ServiceId = "LS" + Guid.NewGuid().ToString("N")[..12],
        CreatedBy = "scope-test", LastUpdatedBy = "scope-test", CreatedDate = DateTimeOffset.UtcNow, Lastupdate = DateTimeOffset.UtcNow, StatusDate = DateTimeOffset.UtcNow
    };
    private sealed class Types : IIdentityUserMemberTypeAccessQuery
    {
        public List<int> Ids { get; set; } = [];
        public Task<List<int>> GetMemberTypeIdsByUserIdAsync(string userId) => Task.FromResult(Ids);
        public Task<List<UserMemberTypeAccessDto>> GetAllByUserAsync() => throw new NotSupportedException();
    }
    private sealed class Units : IIdentityUserRabUnitAccessQuery
    {
        public List<int> Ids { get; set; } = [];
        public Task<List<int>> GetAccessibleOrgNodeIdsAsync(string userId) => Task.FromResult(Ids);
        public Task<List<int>> GetRabUnitIdsByUserIdAsync(string userId) => Task.FromResult(Ids);
        public Task<List<int>> GetScopingUnitIdsAsync(string userId) => throw new NotSupportedException();
        public Task<List<UserRabUnitAccessDto>> GetAllByUserAsync() => throw new NotSupportedException();
    }
}
