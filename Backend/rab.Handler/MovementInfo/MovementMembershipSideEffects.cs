using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Handler.MovementInfo;

internal static class MovementMembershipSideEffects
{
    private const int MovementTypePermanent = 1;

    /// <summary>
    /// Resolves the present-status type a Permanent-to-Mother-Unit movement posts members
    /// out with. Honours <see cref="rab.Models.MovementInfo.PostOutStatusType"/> when it is
    /// one of the two allowed values; falls back to RegularPostingOut for legacy/blank rows.
    /// </summary>
    public static string ResolvePostOutStatusType(rab.Models.MovementInfo model)
    {
        var t = model?.PostOutStatusType;
        return t == PresentStatusType.RTUOnDisciplineIssue
            ? PresentStatusType.RTUOnDisciplineIssue
            : PresentStatusType.RegularPostingOut;
    }

    /// <summary>
    /// Validates that none of a Permanent-to-Mother-Unit movement's members already hold an
    /// active <see cref="rab.Models.PresentStatusInfo"/> of the chosen post-out type (a member
    /// may have at most one active RegularPostingOut and one active RTUOnDisciplineIssue).
    /// Returns a human-readable error message naming the offending members, or null when the
    /// movement is clear to save. Reads membership from the JSON <c>EmployeeIds</c> on the
    /// model (authoritative at save time, before the junction is synced). Members already
    /// persisted in this movement's junction are skipped — their active status may be one
    /// this same movement produced, so only members newly added by this save are checked.
    /// </summary>
    public static async Task<string> ValidatePostOutStatusAvailableAsync(
        Entity db,
        rab.Models.MovementInfo model,
        CancellationToken cancellationToken)
    {
        if (model == null) return null;
        if (model.MovementType != MovementTypePermanent) return null;
        if (!model.DestinedMotherUnitId.HasValue) return null;

        var empIds = ParseEmployeeIds(model.EmployeeIds);
        if (empIds.Length == 0) return null;

        // On update, a member already in this movement may legitimately hold an active
        // post-out status THIS movement's own deferred job created. Re-saving must not
        // flag that as a conflict. Exclude members already persisted in this movement's
        // membership junction; only members newly added by this save are validated.
        // (On insert MovementId is 0 and the junction is empty, so nothing is excluded.)
        var existingMemberIds = await db.MovementEmployee
            .Where(me => me.MovementId == model.MovementId)
            .Select(me => me.EmployeeId)
            .ToListAsync(cancellationToken);
        var newEmpIds = empIds.Where(id => !existingMemberIds.Contains(id)).ToArray();
        if (newEmpIds.Length == 0) return null;

        var postOutType = ResolvePostOutStatusType(model);

        var conflicts = await db.PresentStatusInfo
            .Where(p => newEmpIds.Contains(p.EmployeeID)
                        && p.IsActive
                        && p.PresentStatusType == postOutType)
            .Select(p => p.EmployeeID)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (conflicts.Count == 0) return null;

        var members = await db.EmployeeInfo
            .Where(e => conflicts.Contains(e.EmployeeID))
            .Select(e => new { e.RABID, e.FullNameEN })
            .ToListAsync(cancellationToken);

        var typeLabel = postOutType == PresentStatusType.RTUOnDisciplineIssue
            ? "RTU"
            : "Regular Posting Out";
        var names = string.Join(", ", members.Select(m =>
            string.IsNullOrWhiteSpace(m.FullNameEN)
                ? (m.RABID ?? "Unknown")
                : $"{m.FullNameEN} ({m.RABID})"));

        return $"Cannot save: the following member(s) already have an active {typeLabel} status — {names}. "
             + $"Each member can have only one active {typeLabel}.";
    }

    /// <summary>
    /// Resolves the RAB unit a movement is issued against: the members' own present
    /// unit, taken from their active <see cref="rab.Models.PreviousRABServiceInfo"/>
    /// row — NOT the form's CurrentUnitId (which carries the mother unit). One
    /// movement covers exactly one unit, so every member must sit in the same RAB
    /// unit or have none at all; members without a unit fall back to the default
    /// number configuration. Applies to every move-order type: CC, MO and both
    /// Article 47 variants all number against the issuing member's unit.
    /// Returns the resolved unit (null when no member has one) plus an error message
    /// naming the units when the selection spans more than one.
    /// Reads membership from the JSON <c>EmployeeIds</c> on the model, which is
    /// authoritative at save time — the junction is synced only after the insert.
    /// </summary>
    /// <param name="orderTypeLabel">"CC" / "MO" / "Article 47 (Handover)" … — used in
    /// the error message so the user sees which order was rejected.</param>
    public static async Task<(int? RabUnitId, string Error)> ResolveIssuingRabUnitAsync(
        Entity db,
        rab.Models.MovementInfo model,
        string orderTypeLabel,
        CancellationToken cancellationToken)
    {
        var empIds = ParseEmployeeIds(model?.EmployeeIds);
        if (empIds.Length == 0) return (null, null);

        var unitIds = await db.PreviousRABServiceInfo
            .AsNoTracking()
            .Where(p => empIds.Contains(p.EmployeeID)
                        && p.IsCurrentlyActive
                        && p.RABUnitCodeId != null)
            .Select(p => p.RABUnitCodeId.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        // No member holds a RAB unit → the caller uses the default configuration.
        if (unitIds.Count == 0) return (null, null);
        if (unitIds.Count == 1) return (unitIds[0], null);

        var unitNames = await db.CommonCode
            .AsNoTracking()
            .Where(c => unitIds.Contains(c.CodeId))
            .Select(c => c.CodeValueEN)
            .ToListAsync(cancellationToken);
        var names = string.Join(", ", unitNames.Where(n => !string.IsNullOrWhiteSpace(n)));

        return (null,
            $"Cannot save: all members on one {orderTypeLabel} must belong to the same RAB unit, "
          + "or have no RAB unit. "
          + $"The selected members span {unitIds.Count} units — {names}. "
          + $"Raise a separate {orderTypeLabel} for each unit.");
    }

    public static async Task ApplyExMemberOnPermanentMotherUnitAsync(
        Entity db,
        rab.Models.MovementInfo model,
        string currentUser,
        CancellationToken cancellationToken)
    {
        if (model == null) return;
        if (model.MovementType != MovementTypePermanent) return;
        if (!model.DestinedMotherUnitId.HasValue) return;

        // Membership now comes from the normalized junction, not the JSON blob —
        // this also runs against DB-loaded movements (deferred status job) where
        // the transient EmployeeIds field is null.
        var empIds = await db.MovementEmployee
            .Where(me => me.MovementId == model.MovementId)
            .Select(me => me.EmployeeId)
            .ToArrayAsync(cancellationToken);
        if (empIds.Length == 0) return;

        var now = DateTimeOffset.UtcNow;
        var actor = string.IsNullOrWhiteSpace(currentUser) ? (model.LastUpdatedBy ?? model.CreatedBy ?? "system") : currentUser;
        var releaseDate = model.DateOfRelease;

        var employees = await db.EmployeeInfo
            .Where(e => empIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);

        foreach (var emp in employees)
        {
            if (emp.PostingStatus == PostingStatus.ExMember) continue;
            emp.PostingStatus = PostingStatus.ExMember;
            emp.LastUpdatedBy = actor;
            emp.Lastupdate = now;
        }

        var activeServices = await db.PreviousRABServiceInfo
            .Where(p => empIds.Contains(p.EmployeeID) && p.IsCurrentlyActive)
            .ToListAsync(cancellationToken);

        foreach (var svc in activeServices)
        {
            svc.IsCurrentlyActive = false;
            if (releaseDate.HasValue)
            {
                svc.ServiceTo = releaseDate.Value;
                svc.ServiceToPrecision = "D";
            }
            svc.LastUpdatedBy = actor;
            svc.Lastupdate = now;
        }

        // Open a fresh MO Service History row for each employee at the destined mother unit.
        // Skip employees who already have an open row (ServiceTo IS NULL) at this unit so
        // re-saving the movement doesn't pile up duplicates.
        var destinedUnitId = model.DestinedMotherUnitId.Value;
        var alreadyOpen = await db.MOServHistory
            .Where(h => empIds.Contains(h.EmployeeID)
                        && h.OrgUnitId == destinedUnitId
                        && h.ServiceTo == null)
            .Select(h => h.EmployeeID)
            .ToListAsync(cancellationToken);
        var alreadyOpenSet = new HashSet<int>(alreadyOpen);

        var inserted = 0;
        foreach (var emp in employees)
        {
            if (alreadyOpenSet.Contains(emp.EmployeeID)) continue;
            db.MOServHistory.Add(new rab.Models.MOServHistory
            {
                EmployeeID = emp.EmployeeID,
                OrgId = emp.OrgId,
                OrgUnitId = destinedUnitId,
                ServiceFrom = releaseDate,
                ServiceFromPrecision = releaseDate.HasValue ? "D" : null,
                ServiceTo = null,
                ServiceToPrecision = null,
                Remarks = string.Empty,
                CreatedBy = actor,
                CreatedDate = now,
                LastUpdatedBy = actor,
                Lastupdate = now
            });
            inserted++;
        }

        // Permanent move to a Mother Unit posts each member out with the status type chosen
        // on the movement (RegularPostingOut or RTUOnDisciplineIssue — defaults to the former).
        // Open one PresentStatusInfo row per employee at the destined unit and mirror
        // PersonalInfo.PresentStatus so the personal-info page reflects it.
        //
        // Edit-safety: this movement's OWN prior post-out rows for these members (identified by
        // the destined unit recorded on the row) are deleted first, so re-saving an edited
        // movement REPLACES the row rather than piling up duplicates from a wrong input. The new
        // post-out row then becomes the member's SOLE active status: every other active row for
        // that member is deactivated.
        //
        // RTU vs Regular: a Regular Posting Out records the mother-org destination in
        // MotherOrgTransferredUnitID; an RTU records the (RAB-unit) destination in
        // TransferredUnitID and carries the movement-reason text as the RTU cause. For both the
        // effective date (Dated) is the movement's Date of Release.
        var postOutType = ResolvePostOutStatusType(model);
        var isRtu = postOutType == PresentStatusType.RTUOnDisciplineIssue;

        // RTU cause = the movement-reason dropdown text (CommonCode, CodeType 'MovementReason').
        string rtuCause = null;
        if (isRtu && model.MovementReasonId.HasValue)
        {
            rtuCause = await db.CommonCode
                .Where(c => c.CodeId == model.MovementReasonId.Value && c.CodeType == "MovementReason")
                .Select(c => c.CodeValueEN)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Delete this movement's previously-created post-out rows for these members — i.e.
        // post-out-type rows whose recorded destination is this movement's destined unit.
        var postOutTypes = new[] { PresentStatusType.RegularPostingOut, PresentStatusType.RTUOnDisciplineIssue };
        var priorOwnRows = await db.PresentStatusInfo
            .Where(p => empIds.Contains(p.EmployeeID)
                        && postOutTypes.Contains(p.PresentStatusType)
                        && (p.MotherOrgTransferredUnitID == destinedUnitId || p.TransferredUnitID == destinedUnitId))
            .ToListAsync(cancellationToken);
        var priorOwnIds = new HashSet<int>(priorOwnRows.Select(p => p.PresentStatusID));
        if (priorOwnRows.Count > 0)
        {
            db.PresentStatusInfo.RemoveRange(priorOwnRows);
        }

        // Deactivate every OTHER currently-active status for these members so only the new
        // post-out row stays active (skip the rows we are about to delete).
        var activeToClear = await db.PresentStatusInfo
            .Where(p => empIds.Contains(p.EmployeeID) && p.IsActive)
            .ToListAsync(cancellationToken);
        foreach (var st in activeToClear)
        {
            if (priorOwnIds.Contains(st.PresentStatusID)) continue;
            st.IsActive = false;
            st.LastUpdatedBy = actor;
            st.Lastupdate = now;
        }

        var rpoDated = releaseDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var rpoInserted = 0;
        foreach (var emp in employees)
        {
            db.PresentStatusInfo.Add(new rab.Models.PresentStatusInfo
            {
                EmployeeID = emp.EmployeeID,
                PresentStatusType = postOutType,
                Dated = rpoDated,
                ProfileShift = true,
                MotherOrgTransferredUnitID = isRtu ? (int?)null : destinedUnitId,
                TransferredUnitID = isRtu ? destinedUnitId : (int?)null,
                RTUCause = isRtu ? rtuCause : null,
                DateOfRelease = model.DateOfRelease,
                ReduceFromRABStrength = model.DateOfReduce,
                IsActive = true,
                CreatedBy = actor,
                CreatedDate = now,
                LastUpdatedBy = actor,
                Lastupdate = now
            });
            rpoInserted++;
        }

        if (rpoInserted > 0)
        {
            var personals = await db.PersonalInfo
                .Where(pi => empIds.Contains(pi.EmployeeID))
                .ToListAsync(cancellationToken);
            foreach (var pi in personals)
            {
                pi.PresentStatus = postOutType;
                pi.LastUpdatedBy = actor;
                pi.Lastupdate = now;
            }
        }

        // Date of Reduce/Release has passed → finalise the open posting-out records
        // (drafts opened at movement save) for these employees.
        var openPostings = await db.PermanentPostingMORecord
            .Where(r => r.PostedOutEmployeeId.HasValue
                        && empIds.Contains(r.PostedOutEmployeeId.Value)
                        && !r.IsFinalPostedOut)
            .ToListAsync(cancellationToken);
        foreach (var rec in openPostings)
        {
            rec.IsFinalPostedOut = true;
            rec.LastUpdatedBy = actor;
            rec.Lastupdate = now;
        }

        if (employees.Count > 0 || activeServices.Count > 0 || inserted > 0 || rpoInserted > 0 || openPostings.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// On save of a Permanent movement to a Mother Unit, open a draft
    /// <see cref="rab.Models.PermanentPostingMORecord"/> (IsFinalPostedOut = 0) for each
    /// posted-out employee. Employees who already have an open record (IsFinalPostedOut = 0)
    /// are skipped so re-saving the movement doesn't create duplicates. The record is
    /// finalised (IsFinalPostedOut = 1) later by the deferred job — see
    /// <see cref="ApplyExMemberOnPermanentMotherUnitAsync"/>.
    /// </summary>
    public static async Task InsertPermanentPostingDraftsAsync(
        Entity db,
        rab.Models.MovementInfo model,
        string currentUser,
        CancellationToken cancellationToken)
    {
        if (model == null) return;
        if (model.MovementType != MovementTypePermanent) return;
        if (!model.DestinedMotherUnitId.HasValue) return;

        // Membership now comes from the normalized junction, not the JSON blob —
        // this also runs against DB-loaded movements (deferred status job) where
        // the transient EmployeeIds field is null.
        var empIds = await db.MovementEmployee
            .Where(me => me.MovementId == model.MovementId)
            .Select(me => me.EmployeeId)
            .ToArrayAsync(cancellationToken);
        if (empIds.Length == 0) return;

        var now = DateTimeOffset.UtcNow;
        var actor = string.IsNullOrWhiteSpace(currentUser) ? (model.LastUpdatedBy ?? model.CreatedBy ?? "system") : currentUser;

        // Skip employees who already have an open (not-yet-finalised) posting-out record.
        var alreadyOpen = await db.PermanentPostingMORecord
            .Where(r => r.PostedOutEmployeeId.HasValue
                        && empIds.Contains(r.PostedOutEmployeeId.Value)
                        && !r.IsFinalPostedOut)
            .Select(r => r.PostedOutEmployeeId.Value)
            .ToListAsync(cancellationToken);
        var alreadyOpenSet = new HashSet<int>(alreadyOpen);

        var inserted = 0;
        foreach (var empId in empIds)
        {
            if (alreadyOpenSet.Contains(empId)) continue;
            db.PermanentPostingMORecord.Add(new rab.Models.PermanentPostingMORecord
            {
                PostedOutEmployeeId = empId,
                PostingUnitId = model.DestinedMotherUnitId,
                PossibleReleaseDate = model.DateOfRelease,
                IsReliever = false,
                NoteSheetClearance = null,
                ClearanceGiven = null,
                IsFinalPostedOut = false,
                Status = "Draft",
                CreatedBy = actor,
                CreatedDate = now,
                LastUpdatedBy = actor,
                Lastupdate = now
            });
            inserted++;
        }

        if (inserted > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Direct Permanent RAB-unit movement (created straight on the Movement form,
    /// NOT from a pending posting — no OfficeOrderId): update each member's RAB
    /// service history IMMEDIATELY, exactly like receiving a posting order does —
    /// close the currently-active PreviousRABServiceInfo row (ServiceTo = move date)
    /// and open a new active row at the destined unit with the full hierarchy
    /// resolved from the CommonCode parent chain. Movements raised from the pending
    /// lists carry OfficeOrderId and are skipped — their history updates at Receive.
    /// </summary>
    public static async Task ApplyServiceHistoryOnDirectPermanentRabMoveAsync(
        Entity db,
        rab.Models.MovementInfo model,
        string currentUser,
        CancellationToken cancellationToken)
    {
        if (model == null) return;
        if (model.MovementType != MovementTypePermanent) return;
        if (!model.DestinedRABUnitId.HasValue) return;
        if (model.OfficeOrderId.HasValue) return; // pending-posting flow → history updates at Receive

        var empIds = await db.MovementEmployee
            .Where(me => me.MovementId == model.MovementId)
            .Select(me => me.EmployeeId)
            .ToArrayAsync(cancellationToken);
        if (empIds.Length == 0) return;

        var now = DateTimeOffset.UtcNow;
        var actor = string.IsNullOrWhiteSpace(currentUser) ? (model.LastUpdatedBy ?? model.CreatedBy ?? "system") : currentUser;
        var moveDate = model.DateOfRelease ?? model.LetterDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        // Resolve the destined unit's hierarchy by walking UP the CommonCode chain
        // and classifying nodes by CodeType (same rules as posting-order receive).
        int? rabUnit = null, wing = null, branch = null, subBranch = null, section = null, subSection = null;
        var currentId = (int?)model.DestinedRABUnitId.Value;
        var visited = new HashSet<int>();
        while (currentId.HasValue && visited.Add(currentId.Value))
        {
            var code = await db.CommonCode.AsNoTracking()
                .Where(c => c.CodeId == currentId.Value)
                .Select(c => new { c.CodeId, c.CodeType, c.ParentCodeId })
                .FirstOrDefaultAsync(cancellationToken);
            if (code == null) break;

            switch (code.CodeType?.Trim())
            {
                case CommonCodeType.RabUnit:
                case CommonCodeType.RABUNIT:       rabUnit    = code.CodeId; break;
                case CommonCodeType.RabWing:       wing       = code.CodeId; break;
                case CommonCodeType.RabBranch:     branch     = code.CodeId; break;
                case CommonCodeType.RabSubBranch:  subBranch  = code.CodeId; break;
                case CommonCodeType.RabSection:    section    = code.CodeId; break;
                case CommonCodeType.RabSubSection: subSection = code.CodeId; break;
            }
            currentId = code.ParentCodeId;
        }

        var employees = await db.EmployeeInfo
            .Where(e => empIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);

        foreach (var empId in empIds)
        {
            // Close the currently-active service row(s).
            var actives = await db.PreviousRABServiceInfo
                .Where(p => p.EmployeeID == empId && p.IsCurrentlyActive)
                .ToListAsync(cancellationToken);
            foreach (var svc in actives)
            {
                svc.IsCurrentlyActive = false;
                svc.ServiceTo = moveDate;
                svc.ServiceToPrecision = "D";
                svc.LastUpdatedBy = actor;
                svc.Lastupdate = now;
            }

            var employee = employees.FirstOrDefault(e => e.EmployeeID == empId);

            var maxId = await db.PreviousRABServiceInfo
                .Where(p => p.EmployeeID == empId)
                .MaxAsync(p => (int?)p.PreviousRABServiceID, cancellationToken) ?? 0;

            db.PreviousRABServiceInfo.Add(new rab.Models.PreviousRABServiceInfo
            {
                EmployeeID = empId,
                PreviousRABServiceID = maxId + 1,
                RABUnitCodeId = rabUnit,
                RABWingCodeId = wing,
                RABBranchCodeId = branch,
                RABSubBranchCodeId = subBranch,
                RABSectionCodeId = section,
                RABSubSectionCodeId = subSection,
                ServiceFrom = moveDate,
                ServiceFromPrecision = "D",
                ServiceTo = null,
                IsCurrentlyActive = true,
                Appointment = employee?.Appointment,
                Remarks = model.LetterNo != null ? $"Movement {model.LetterNo}" : null,
                CreatedBy = actor,
                CreatedDate = now,
                LastUpdatedBy = actor,
                Lastupdate = now
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static int[] ParseEmployeeIds(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return Array.Empty<int>();
        try
        {
            var ids = JsonSerializer.Deserialize<int[]>(json);
            return ids ?? Array.Empty<int>();
        }
        catch
        {
            return Array.Empty<int>();
        }
    }

    /// <summary>
    /// Reconciles the normalized <c>MovementEmployee</c> junction rows for a
    /// movement against its JSON <c>EmployeeIds</c> array (dual-write during the
    /// JSON→table transition). Adds missing members, removes ones no longer in
    /// the array. Distinct ids only; duplicates in the JSON collapse to one row.
    /// Call AFTER the MovementInfo row has been persisted (so MovementId and the
    /// FK target exist).
    /// </summary>
    public static async Task SyncMovementEmployeesAsync(
        Entity db,
        int movementId,
        string employeeIdsJson,
        CancellationToken cancellationToken)
    {
        if (db == null || movementId <= 0) return;

        var desired = new HashSet<int>(ParseEmployeeIds(employeeIdsJson));

        var existing = await db.MovementEmployee
            .Where(me => me.MovementId == movementId)
            .ToListAsync(cancellationToken);
        var existingSet = new HashSet<int>(existing.Select(e => e.EmployeeId));

        var toRemove = existing.Where(e => !desired.Contains(e.EmployeeId)).ToList();
        if (toRemove.Count > 0)
            db.MovementEmployee.RemoveRange(toRemove);

        var added = 0;
        foreach (var empId in desired)
        {
            if (existingSet.Contains(empId)) continue;
            db.MovementEmployee.Add(new MovementEmployee { MovementId = movementId, EmployeeId = empId });
            added++;
        }

        if (toRemove.Count > 0 || added > 0)
            await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Populates each movement's transient <see cref="MovementInfo.EmployeeIds"/>
    /// JSON array from the normalized junction, so reads keep the wire contract
    /// the frontend expects (a JSON array string of ids) now that the column is
    /// no longer persisted. One batched query over all supplied movements.
    /// </summary>
    public static async Task HydrateEmployeeIdsAsync(
        Entity db,
        IReadOnlyList<rab.Models.MovementInfo> movements,
        CancellationToken cancellationToken)
    {
        if (db == null || movements == null || movements.Count == 0) return;

        var ids = movements.Select(m => m.MovementId).Distinct().ToList();
        var pairs = await db.MovementEmployee
            .Where(me => ids.Contains(me.MovementId))
            .Select(me => new { me.MovementId, me.EmployeeId })
            .ToListAsync(cancellationToken);

        var byMovement = pairs
            .GroupBy(p => p.MovementId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.EmployeeId).OrderBy(x => x).ToList());

        foreach (var m in movements)
        {
            var list = byMovement.TryGetValue(m.MovementId, out var l) ? l : new List<int>();
            m.EmployeeIds = JsonSerializer.Serialize(list);
        }
    }
}
