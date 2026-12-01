using Handler.PostingReceive;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using rab.Models;
using Xunit;

namespace rab.Api.Tests;

[Collection("Employee lookup SQL")]
public class PostingJoiningHistoryTests
{
    private static readonly DateOnly JoinedOn = new(2026, 11, 15);
    private static readonly DateTimeOffset UpdatedAt = new(2026, 11, 15, 10, 0, 0, TimeSpan.Zero);

    [SqlServerFact]
    public async Task SameActiveWorkplaceUpdatesOneRowAndPreservesExistingDocuments()
    {
        await using var fixture = await Fixture.CreateAsync();
        var history = fixture.History(1, true, fixture.BranchA.CodeId);
        history.DocumentPath = "existing-document.pdf";
        history.FilesReferences = "[{\"FileId\":123}]";
        history.PostingAuth = "existing-authority";
        history.Remarks = "Existing service notes";
        history.ServiceTo = new DateOnly(2026, 11, 10);
        var created = history.CreatedDate;
        fixture.Db.PreviousRABServiceInfo.Add(history);
        await fixture.Db.SaveChangesAsync();

        await fixture.JoinAsync(fixture.Receipt, fixture.BranchA.CodeId);
        fixture.Db.ChangeTracker.Clear();
        var saved = Assert.Single(await fixture.Db.PreviousRABServiceInfo
            .Where(h => h.EmployeeID == fixture.Employee.EmployeeID).ToListAsync());
        Assert.Equal(1, saved.PreviousRABServiceID);
        Assert.True(saved.IsCurrentlyActive);
        Assert.Equal(JoinedOn, saved.ServiceFrom);
        Assert.Null(saved.ServiceTo);
        Assert.Null(saved.ServiceToPrecision);
        Assert.Equal(created, saved.CreatedDate);
        Assert.Equal("original-entry", saved.CreatedBy);
        Assert.Equal("existing-document.pdf", saved.DocumentPath);
        Assert.Equal("[{\"FileId\":123}]", saved.FilesReferences);
        Assert.Equal("existing-authority", saved.PostingAuth);
        Assert.Equal("Existing service notes", saved.Remarks);
        Assert.Equal("joining-test", saved.LastUpdatedBy);
        Assert.Equal(UpdatedAt, saved.Lastupdate);
        Assert.Equal(fixture.Receipt.Id, saved.SourcePostingReceiveId);
        var receipt = await fixture.Db.PostingReceive.SingleAsync(r => r.Id == fixture.Receipt.Id);
        Assert.Equal(saved.PreviousRABServiceID, receipt.JoinedPreviousRABServiceId);
    }

    [SqlServerFact]
    public async Task DifferentBranchUnderSameUnitCreatesNewServiceAndClosesOldService()
    {
        await using var fixture = await Fixture.CreateAsync();
        fixture.Db.PreviousRABServiceInfo.Add(fixture.History(1, true, fixture.BranchA.CodeId));
        await fixture.Db.SaveChangesAsync();

        await fixture.JoinAsync(fixture.Receipt, fixture.BranchB.CodeId, "Joined branch B");
        fixture.Db.ChangeTracker.Clear();
        var rows = await fixture.Db.PreviousRABServiceInfo
            .Where(h => h.EmployeeID == fixture.Employee.EmployeeID).OrderBy(h => h.PreviousRABServiceID).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.False(rows[0].IsCurrentlyActive);
        Assert.Equal(JoinedOn, rows[0].ServiceTo);
        Assert.Equal("D", rows[0].ServiceToPrecision);
        Assert.True(rows[1].IsCurrentlyActive);
        Assert.Equal(fixture.BranchB.CodeId, rows[1].RABBranchCodeId);
        Assert.Equal("Joined branch B", rows[1].Remarks);
        Assert.Equal(rows[1].PreviousRABServiceID,
            (await fixture.Db.PostingReceive.SingleAsync(r => r.Id == fixture.Receipt.Id)).JoinedPreviousRABServiceId);
    }

    [SqlServerFact]
    public async Task EarlierInactiveVisitIsRetainedAndDoesNotGetReused()
    {
        await using var fixture = await Fixture.CreateAsync();
        fixture.Db.PreviousRABServiceInfo.Add(fixture.History(1, false, fixture.BranchA.CodeId));
        await fixture.Db.SaveChangesAsync();

        await fixture.JoinAsync(fixture.Receipt, fixture.BranchA.CodeId);
        fixture.Db.ChangeTracker.Clear();
        var rows = await fixture.Db.PreviousRABServiceInfo
            .Where(h => h.EmployeeID == fixture.Employee.EmployeeID).OrderBy(h => h.PreviousRABServiceID).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.False(rows[0].IsCurrentlyActive);
        Assert.Equal(new DateOnly(2026, 1, 1), rows[0].ServiceFrom);
        Assert.True(rows[1].IsCurrentlyActive);
        Assert.Equal(JoinedOn, rows[1].ServiceFrom);
    }

    [SqlServerFact]
    public async Task ReusingAnAlreadyLinkedServicePreservesBothReceiptReferences()
    {
        await using var fixture = await Fixture.CreateAsync();
        var oldReceipt = fixture.NewReceipt();
        fixture.Db.PostingReceive.Add(oldReceipt);
        await fixture.Db.SaveChangesAsync();
        var history = fixture.History(1, true, fixture.BranchA.CodeId);
        history.SourcePostingReceiveId = oldReceipt.Id;
        oldReceipt.JoinedPreviousRABServiceId = 1;
        fixture.Db.PreviousRABServiceInfo.Add(history);
        await fixture.Db.SaveChangesAsync();

        await fixture.JoinAsync(fixture.Receipt, fixture.BranchA.CodeId, "Updated joining notes");
        // A repeat must continue to reuse the same row.
        await fixture.JoinAsync(fixture.Receipt, fixture.BranchA.CodeId, "Updated joining notes");
        fixture.Db.ChangeTracker.Clear();
        var saved = Assert.Single(await fixture.Db.PreviousRABServiceInfo
            .Where(h => h.EmployeeID == fixture.Employee.EmployeeID).ToListAsync());
        Assert.Equal(oldReceipt.Id, saved.SourcePostingReceiveId);
        Assert.Equal("Updated joining notes", saved.Remarks);
        var receipts = await fixture.Db.PostingReceive.Where(r => r.EmployeeId == fixture.Employee.EmployeeID).ToListAsync();
        Assert.Equal(2, receipts.Count);
        Assert.All(receipts, receipt => Assert.Equal(saved.PreviousRABServiceID, receipt.JoinedPreviousRABServiceId));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public Entity Db { get; private init; }
        private IDbContextTransaction Transaction { get; init; }
        public EmployeeInfo Employee { get; private set; }
        public CommonCode Unit { get; private set; }
        public CommonCode BranchA { get; private set; }
        public CommonCode BranchB { get; private set; }
        public PostingReceive Receipt { get; private set; }

        public static async Task<Fixture> CreateAsync()
        {
            var db = new Entity(new DbContextOptionsBuilder<Entity>()
                .UseSqlServer(Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB")).Options);
            var fixture = new Fixture { Db = db, Transaction = await db.Database.BeginTransactionAsync() };
            try
            {
                var now = UpdatedAt;
                var org = new MotherOrg { OrgNameEN = "Joining history test", Status = true,
                    CreatedBy = "joining-test", LastUpdatedBy = "joining-test", CreatedDate = now, Lastupdate = now };
                db.MotherOrg.Add(org);
                await db.SaveChangesAsync();
                fixture.Employee = new EmployeeInfo { LastMotherUnit = org.OrgId, OrgId = org.OrgId,
                    FullNameEN = "Joining history test", ServiceId = "JH" + Guid.NewGuid().ToString("N")[..12],
                    PostingStatus = PostingStatus.Servings, CreatedBy = "joining-test", LastUpdatedBy = "joining-test",
                    CreatedDate = now, Lastupdate = now, StatusDate = now };
                fixture.Unit = new CommonCode { OrgId = org.OrgId, CodeType = "RabUnit", CodeValueEN = "Joining test unit", Status = true };
                db.EmployeeInfo.Add(fixture.Employee);
                db.CommonCode.Add(fixture.Unit);
                await db.SaveChangesAsync();
                fixture.BranchA = new CommonCode { OrgId = org.OrgId, ParentCodeId = fixture.Unit.CodeId,
                    CodeType = "RabBranch", CodeValueEN = "Joining test branch A", Status = true };
                fixture.BranchB = new CommonCode { OrgId = org.OrgId, ParentCodeId = fixture.Unit.CodeId,
                    CodeType = "RabBranch", CodeValueEN = "Joining test branch B", Status = true };
                db.CommonCode.AddRange(fixture.BranchA, fixture.BranchB);
                fixture.Receipt = fixture.NewReceipt();
                db.PostingReceive.Add(fixture.Receipt);
                await db.SaveChangesAsync();
                return fixture;
            }
            catch { await fixture.DisposeAsync(); throw; }
        }

        public PostingReceive NewReceipt() => new() { EmployeeId = Employee.EmployeeID,
            TransferRabUnitId = Unit.CodeId, CreatedBy = "joining-test", LastUpdatedBy = "joining-test",
            CreatedDate = UpdatedAt, Lastupdate = UpdatedAt };

        public PreviousRABServiceInfo History(int id, bool active, int branchId) => new() {
            EmployeeID = Employee.EmployeeID, PreviousRABServiceID = id, IsCurrentlyActive = active,
            RABUnitCodeId = Unit.CodeId, RABBranchCodeId = branchId, ServiceFrom = new DateOnly(2026, 1, 1),
            CreatedBy = "original-entry", LastUpdatedBy = "original-entry",
            CreatedDate = UpdatedAt.AddDays(-30), Lastupdate = UpdatedAt.AddDays(-30)
        };

        public async Task JoinAsync(PostingReceive receipt, int branchId, string remarks = null)
        {
            await PostingJoiningHistory.ApplyAsync(Db, receipt, JoinedOn, remarks, null,
                (Unit.CodeId, null, branchId, null, null, null), "joining-test", UpdatedAt, CancellationToken.None);
            await Db.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await Transaction.RollbackAsync();
            await Transaction.DisposeAsync();
            await Db.DisposeAsync();
        }
    }
}
