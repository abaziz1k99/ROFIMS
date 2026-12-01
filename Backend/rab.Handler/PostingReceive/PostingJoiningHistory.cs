using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Handler.PostingReceive;

/// <summary>Updates service history inside the joining transaction and employee lock.</summary>
public static class PostingJoiningHistory
{
    public static async Task ApplyAsync(Entity db, rab.Models.PostingReceive receipt,
        DateOnly joiningDate, string joiningRemarks, int? appointment,
        (int? RabUnitCodeId, int? RabWingCodeId, int? RabBranchCodeId,
            int? RabSubBranchCodeId, int? RabSectionCodeId, int? RabSubSectionCodeId) hierarchy,
        string actor, DateTimeOffset now, CancellationToken ct)
    {
        var active = await db.PreviousRABServiceInfo
            .Where(service => service.EmployeeID == receipt.EmployeeId && service.IsCurrentlyActive)
            .ToListAsync(ct);
        var hasWorkplace = hierarchy.RabUnitCodeId.HasValue || hierarchy.RabWingCodeId.HasValue
            || hierarchy.RabBranchCodeId.HasValue || hierarchy.RabSubBranchCodeId.HasValue
            || hierarchy.RabSectionCodeId.HasValue || hierarchy.RabSubSectionCodeId.HasValue;
        var matching = hasWorkplace ? active
            .Where(service => service.RABUnitCodeId == hierarchy.RabUnitCodeId
                && service.RABWingCodeId == hierarchy.RabWingCodeId
                && service.RABBranchCodeId == hierarchy.RabBranchCodeId
                && service.RABSubBranchCodeId == hierarchy.RabSubBranchCodeId
                && service.RABSectionCodeId == hierarchy.RabSectionCodeId
                && service.RABSubSectionCodeId == hierarchy.RabSubSectionCodeId)
            .OrderByDescending(service => service.ServiceFrom)
            .ThenByDescending(service => service.PreviousRABServiceID)
            .FirstOrDefault() : null;

        foreach (var service in active.Where(service => service != matching))
        {
            service.IsCurrentlyActive = false;
            service.ServiceTo = joiningDate;
            service.ServiceToPrecision = "D";
            service.LastUpdatedBy = actor;
            service.Lastupdate = now;
        }

        var remarks = SendingRemarkType.HistoryRemarks(receipt.SendingRemark, receipt.SendingRemarkType, joiningRemarks);
        if (matching == null)
        {
            var maxId = await db.PreviousRABServiceInfo.Where(service => service.EmployeeID == receipt.EmployeeId)
                .MaxAsync(service => (int?)service.PreviousRABServiceID, ct) ?? 0;
            matching = new rab.Models.PreviousRABServiceInfo
            {
                EmployeeID = receipt.EmployeeId,
                PreviousRABServiceID = maxId + 1,
                RABUnitCodeId = hierarchy.RabUnitCodeId,
                RABWingCodeId = hierarchy.RabWingCodeId,
                RABBranchCodeId = hierarchy.RabBranchCodeId,
                RABSubBranchCodeId = hierarchy.RabSubBranchCodeId,
                RABSectionCodeId = hierarchy.RabSectionCodeId,
                RABSubSectionCodeId = hierarchy.RabSubSectionCodeId,
                CreatedBy = actor,
                CreatedDate = now
            };
            db.PreviousRABServiceInfo.Add(matching);
        }

        matching.ServiceFrom = joiningDate;
        matching.ServiceFromPrecision = "D";
        matching.ServiceTo = null;
        matching.ServiceToPrecision = null;
        matching.IsCurrentlyActive = true;
        matching.Appointment = appointment ?? matching.Appointment;
        // Preserve the original source when a later receipt reuses the same row.
        matching.SourcePostingReceiveId ??= receipt.Id;
        if (remarks != null) matching.Remarks = remarks;
        matching.LastUpdatedBy = actor;
        matching.Lastupdate = now;
        receipt.JoinedPreviousRABServiceId = matching.PreviousRABServiceID;
    }
}
