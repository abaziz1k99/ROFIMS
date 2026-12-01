using rab.Models;
using Xunit;

namespace rab.Api.Tests;

public class InterPostingWorkplaceSnapshotTests
{
    [Fact]
    public void LaterPostingsDoNotChangeEitherLanguageOrOfficeOrder()
    {
        var original = Member();
        var json = InterPostingWorkplaceSnapshot.Capture([original]);
        original.PrevRabServiceChain = "Unit A/ Unit B/ Unit C/ Unit D";
        original.PrevRabServiceChainBN = "ইউনিট ক/ ইউনিট খ/ ইউনিট গ/ ইউনিট ঘ";
        original.MotherUnitName = "Changed mother unit";
        InterPostingWorkplaceSnapshot.Apply(json, [original]);
        Assert.Equal("Mother unit, District/ Unit A/ Unit B", original.ApprovedPreviousWorkplace);
        Assert.Equal("মাতৃ ইউনিট, জেলা/ ইউনিট ক/ ইউনিট খ", original.ApprovedPreviousWorkplaceBN);

        var order = new VwNewPostingOrderWithEmployees { NoteSheetId = 11, EmployeeId = 7 };
        InterPostingWorkplaceSnapshot.Apply(new Dictionary<int, string> { [11] = json }, [order]);
        Assert.Equal(original.ApprovedPreviousWorkplace, order.ApprovedPreviousWorkplace);
        Assert.Equal(original.ApprovedPreviousWorkplaceBN, order.ApprovedPreviousWorkplaceBN);
    }

    [Fact]
    public void MergedOrderUsesEachMembersSourceNoteSheet()
    {
        var first = Member();
        var second = Member();
        second.PrevRabServiceChain = "Unit X";
        var rows = new[] {
            new VwNewPostingOrderWithEmployees { NoteSheetId = 11, EmployeeId = 7 },
            new VwNewPostingOrderWithEmployees { NoteSheetId = 12, EmployeeId = 7 }
        };
        InterPostingWorkplaceSnapshot.Apply(new Dictionary<int, string> {
            [11] = InterPostingWorkplaceSnapshot.Capture([first]),
            [12] = InterPostingWorkplaceSnapshot.Capture([second])
        }, rows);
        Assert.Equal("Mother unit, District/ Unit A/ Unit B", rows[0].ApprovedPreviousWorkplace);
        Assert.Equal("Mother unit, District/ Unit X", rows[1].ApprovedPreviousWorkplace);
    }

    [Fact]
    public void KeepsEarlierVisitAndRemovesOnlyLatestDestination()
    {
        var row = Member();
        row.PrevRabServiceChain = "Unit C/ Unit A/ Unit C";
        var snapshot = InterPostingWorkplaceSnapshot.Parse(InterPostingWorkplaceSnapshot.Capture([row]))[7];
        Assert.Equal("Mother unit, District/ Unit C/ Unit A", snapshot.PreviousWorkplace);
    }

    [Fact]
    public void BlankApprovedValueDoesNotBecomeLiveHistory()
    {
        var row = new VwDraftInterPostingWithEmployees { EmployeeId = 7 };
        var json = InterPostingWorkplaceSnapshot.Capture([row]);
        row.PrevRabServiceChain = "Later workplace";
        InterPostingWorkplaceSnapshot.Apply(json, [row]);
        Assert.Equal("", row.ApprovedPreviousWorkplace);
        Assert.Equal("", row.ApprovedPreviousWorkplaceBN);
    }

    [Fact]
    public void DraftWithoutSnapshotKeepsLiveValues()
    {
        var row = Member();
        InterPostingWorkplaceSnapshot.Apply(null, [row]);
        Assert.Null(row.ApprovedPreviousWorkplace);
        Assert.Equal("Unit A/ Unit B/ Unit C", row.PrevRabServiceChain);
    }

    [Fact]
    public void BanglaFallsBackToEnglishAndMatchesDeepestDestination()
    {
        var row = new VwDraftInterPostingWithEmployees {
            EmployeeId = 7, MotherUnitName = "Mother", MotherUnitNameBN = "",
            MotherUnitDistrictName = "District", PrevRabServiceChain = "Unit A/ Wing B",
            TransferRabUnitName = "Unit B, Wing B"
        };
        var snapshot = InterPostingWorkplaceSnapshot.Parse(InterPostingWorkplaceSnapshot.Capture([row]))[7];
        Assert.Equal("Mother, District/ Unit A", snapshot.PreviousWorkplace);
        Assert.Equal(snapshot.PreviousWorkplace, snapshot.PreviousWorkplaceBN);
    }

    private static VwDraftInterPostingWithEmployees Member() => new() {
        EmployeeId = 7, MotherUnitName = "Mother unit", MotherUnitNameBN = "মাতৃ ইউনিট",
        MotherUnitDistrictName = "District", MotherUnitDistrictNameBN = "জেলা",
        PrevRabServiceChain = "Unit A/ Unit B/ Unit C",
        PrevRabServiceChainBN = "ইউনিট ক/ ইউনিট খ/ ইউনিট গ",
        TransferRabUnitName = "Unit C", TransferRabUnitNameBN = "ইউনিট গ"
    };
}
