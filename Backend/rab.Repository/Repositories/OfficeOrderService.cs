using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using rab.Model.Enums;
using ViewModels;

namespace Repositories;

public class OfficeOrderService : IOfficeOrderService
{
    private readonly Entity _db;

    public OfficeOrderService(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> CreateOfficeOrderAsync(
        string letterNo,
        string letterDate,
        int? noteSheetId,
        string subject,
        string addressTo,
        string referenceNo,
        string body,
        string onulipi,
        string attachments,
        string textType,
        string filesReferences,
        string remarks,
        string createdBy,
        CancellationToken cancellationToken = default,
        int? postingOrderNumberConfigId = null,
        int? approvalEmployeeId = null,
        OfficeOrderOwnFields ownFields = null)
    {
        // No note sheet → "Office Order without notesheet": the order carries the note-sheet
        // style inputs (subject, member types, unit, members) itself via ownFields.
        var withoutNoteSheet = !noteSheetId.HasValue || noteSheetId.Value <= 0;
        if (!DateOnly.TryParse(letterDate, out var parsedDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid letter date." };

        NoteSheetInfo noteSheet = null;
        if (withoutNoteSheet)
        {
            if (ownFields == null)
                return new ResultViewModel { StatusCode = 400, Description = "Office order details are required." };
            // Subject is picked from the master (id) or written by hand (text only).
            if (ownFields.NoteSheetSubjectId is not > 0 && string.IsNullOrWhiteSpace(subject))
                return new ResultViewModel { StatusCode = 400, Description = "Subject is required." };
        }
        else
        {
            noteSheet = await _db.NoteSheetInfo
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.NoteSheetId == noteSheetId.Value, cancellationToken);
            if (noteSheet == null)
                return new ResultViewModel { StatusCode = 404, Description = "NoteSheet not found." };
        }

        // Auto-generate LetterNo from PostingOrderNumberConfig if not provided
        var generatedNo = letterNo?.Trim();
        if (string.IsNullOrWhiteSpace(generatedNo))
        {
            var config = postingOrderNumberConfigId.HasValue && postingOrderNumberConfigId.Value > 0
                ? await _db.PostingOrderNumberConfig
                    .FirstOrDefaultAsync(c => c.ConfigId == postingOrderNumberConfigId.Value && c.Status, cancellationToken)
                : await _db.PostingOrderNumberConfig
                    .FirstOrDefaultAsync(c => c.PostingType == PostingType.General && c.Status, cancellationToken);
            if (config == null)
                return new ResultViewModel { StatusCode = 400, Description = "Number config not found for General type." };

            var now2 = DateTimeOffset.UtcNow;
            // The reset applies ONLY to dated sequences (IncludeDate), and only when the YEAR
            // rolls over — the number carries the year, so restarting keeps it unique. A number
            // with no date in it is one continuous run and must never restart, and a month
            // rollover never resets either (the month is not part of the uniqueness).
            if (config.IncludeDate && config.CurrentYear != now2.Year)
                config.CurrentNumber = config.StartNumber - 1;
            config.CurrentYear = now2.Year;
            config.CurrentMonth = now2.Month;
            config.CurrentNumber++;

            var isBangla = noteSheet != null ? noteSheet.TextType == 1 : textType == "bn";
            var prefix = isBangla && !string.IsNullOrEmpty(config.PrefixBN) ? config.PrefixBN : config.Prefix;
            var yearStr = now2.Year.ToString();
            var monthStr = now2.Month.ToString("D2");
            var numberStr = config.CurrentNumber.ToString();

            if (isBangla)
            {
                yearStr = ToBanglaDigits(yearStr);
                monthStr = ToBanglaDigits(monthStr);
                numberStr = ToBanglaDigits(numberStr);
            }

            generatedNo = config.IncludeDate ? $"{prefix}/{yearStr}/{monthStr}/{numberStr}" : $"{prefix}/{numberStr}";
            config.Lastupdate = now2;
        }

        var now = DateTimeOffset.UtcNow;
        var user = createdBy ?? "system";

        var master = new GeneralNotesheetOfficeOrder
        {
            LetterNo = generatedNo,
            LetterDate = parsedDate,
            NoteSheetId = withoutNoteSheet ? null : noteSheetId,
            Subject = subject,
            AddressTo = addressTo,
            ReferenceNo = referenceNo,
            Body = body,
            Onulipi = onulipi,
            Attachments = attachments,
            TextType = textType,
            FilesReferences = filesReferences,
            Remarks = remarks,
            Status = "Draft",
            ApprovalEmployeeId = approvalEmployeeId,
            ApprovalStatus = approvalEmployeeId.HasValue ? ApprovalStatus.Pending : null,
            CreatedBy = user,
            CreatedDate = now
        };
        if (withoutNoteSheet)
        {
            ApplyOwnFields(master, ownFields);
            SyncMembers(master, ownFields.Members, user, now);
        }
        else if (ownFields?.ShowMembersTable is bool showTable)
        {
            // The show/hide choice is the order's own even when the members come from a note sheet.
            master.ShowMembersTable = showTable;
        }
        _db.GeneralNotesheetOfficeOrder.Add(master);
        // One SaveChanges → the order, its members and the number-config bump commit together.
        await _db.SaveChangesAsync(cancellationToken);

        return new ResultViewModel { StatusCode = 200, Description = "Office Order created successfully.", Data = master.Id };
    }

    public async Task<ResultViewModel> UpdateOfficeOrderAsync(
        int id,
        string letterNo,
        string letterDate,
        string subject,
        string addressTo,
        string referenceNo,
        string body,
        string onulipi,
        string attachments,
        string textType,
        string filesReferences,
        string status,
        string remarks,
        string updatedBy,
        CancellationToken cancellationToken = default,
        int? approvalEmployeeId = null,
        OfficeOrderOwnFields ownFields = null)
    {
        var master = await _db.GeneralNotesheetOfficeOrder
            .Include(m => m.Members)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Office Order not found." };
        if (master.ApprovalStatus == ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot update an approved Office Order." };

        // Own inputs apply only to an order without a note sheet; others read them off the note sheet.
        if (master.NoteSheetId == null && ownFields != null)
        {
            if (ownFields.NoteSheetSubjectId is not > 0 && string.IsNullOrWhiteSpace(subject))
                return new ResultViewModel { StatusCode = 400, Description = "Subject is required." };
            ApplyOwnFields(master, ownFields);
            if (ownFields.Members != null)
                SyncMembers(master, ownFields.Members, updatedBy ?? "system", DateTimeOffset.UtcNow);
        }
        else if (ownFields?.ShowMembersTable is bool showTable)
        {
            // The show/hide choice is the order's own even when the members come from a note sheet.
            master.ShowMembersTable = showTable;
        }

        if (!string.IsNullOrWhiteSpace(letterNo)) master.LetterNo = letterNo;
        if (DateOnly.TryParse(letterDate, out var parsedDate)) master.LetterDate = parsedDate;
        master.Subject = subject;
        master.AddressTo = addressTo;
        master.ReferenceNo = referenceNo;
        master.Body = body;
        master.Onulipi = onulipi;
        master.Attachments = attachments;
        master.TextType = textType;
        master.FilesReferences = filesReferences;
        master.Remarks = remarks;
        if (!string.IsNullOrWhiteSpace(status)) master.Status = status;

        if (approvalEmployeeId.HasValue)
        {
            master.ApprovalEmployeeId = approvalEmployeeId;
            if (master.ApprovalStatus == null)
                master.ApprovalStatus = ApprovalStatus.Pending;
        }

        master.LastUpdatedBy = updatedBy ?? "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Office Order updated successfully." };
    }

    public async Task<List<GeneralNotesheetOfficeOrderDto>> GetGeneralNotesheetOfficeOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.GeneralNotesheetOfficeOrder
            .AsNoTracking()
            .Where(m => !m.IsDeleted)
            .OrderByDescending(m => m.Id)
            .Select(m => new GeneralNotesheetOfficeOrderDto
            {
                Id = m.Id,
                LetterNo = m.LetterNo,
                LetterDate = m.LetterDate.ToString("yyyy-MM-dd"),
                NoteSheetId = m.NoteSheetId,
                NoteSheetNo = m.NoteSheetInfo != null ? m.NoteSheetInfo.NoteSheetNo : null,
                // Without a note sheet the order holds its own member types.
                EmployeeTypeIds = m.NoteSheetInfo != null ? m.NoteSheetInfo.EmployeeTypeIds : m.EmployeeTypeIds,
                OrderFormat = m.OrderFormat,
                Subject = m.Subject,
                TextType = m.TextType,
                Status = m.Status,
                Remarks = m.Remarks,
                CreatedBy = m.CreatedBy,
                CreatedDate = m.CreatedDate,
                ApprovalEmployeeId = m.ApprovalEmployeeId,
                ApprovalStatus = m.ApprovalStatus,
                ApprovalNote = m.ApprovalNote,
                CancelReason = m.CancelReason,
                ApprovalDate = m.ApprovalDate
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<GeneralNotesheetOfficeOrderWithDetailsDto> GetOfficeOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.VwGeneralNotesheetOfficeOrderDetails
            .AsNoTracking()
            .Where(v => v.Id == id && !v.IsDeleted)
            .Select(v => new GeneralNotesheetOfficeOrderWithDetailsDto
            {
                Id = v.Id,
                LetterNo = v.LetterNo,
                LetterDate = v.LetterDate.ToString("yyyy-MM-dd"),
                NoteSheetId = v.NoteSheetId,
                NoteSheetNo = v.NoteSheetNo,
                Subject = v.Subject,
                AddressTo = v.AddressTo,
                ReferenceNo = v.ReferenceNo,
                Body = v.Body,
                Onulipi = v.Onulipi,
                Attachments = v.Attachments,
                TextType = v.TextType,
                FilesReferences = v.FilesReferences,
                Status = v.Status,
                Remarks = v.Remarks,
                CreatedBy = v.CreatedBy,
                CreatedDate = v.CreatedDate,
                ApprovalEmployeeId = v.ApprovalEmployeeId,
                ApprovalStatus = v.ApprovalStatus,
                ApprovalNote = v.ApprovalNote,
                CancelReason = v.CancelReason,
                ApprovalDate = v.ApprovalDate,
                // Own note-sheet style inputs (office order without a note sheet)
                NoteSheetSubjectId = v.NoteSheetSubjectId,
                EmployeeTypeIds = v.EmployeeTypeIds,
                ShowMembersTable = v.ShowMembersTable,
                OrderFormat = v.OrderFormat,
                UnitId = v.UnitId,
                WingBattalionId = v.WingBattalionId,
                BranchId = v.BranchId,
                SubBranchId = v.SubBranchId,
                SectionId = v.SectionId,
                SubSectionId = v.SubSectionId,
                // NoteSheet content
                NsMainText = v.NsMainText,
                NsNote = v.NsNote,
                NsParagraphText = v.NsParagraphText,
                // Approval person details
                ApprovalEmployeeName = v.ApprovalEmployeeName,
                ApprovalEmployeeNameBN = v.ApprovalEmployeeNameBN,
                ApprovalEmployeeRank = v.ApprovalEmployeeRank,
                ApprovalEmployeeRankBN = v.ApprovalEmployeeRankBN,
                ApprovalEmployeeAppointment = v.ApprovalEmployeeAppointment,
                ApprovalEmployeeAppointmentBN = v.ApprovalEmployeeAppointmentBN,
                ApprovalEmployeeRabUnit = v.ApprovalEmployeeRabUnit,
                ApprovalEmployeeRabUnitBN = v.ApprovalEmployeeRabUnitBN,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<OfficeOrderMemberDto>> GetOfficeOrderMembersAsync(int officeOrderId, CancellationToken cancellationToken = default)
    {
        return await _db.GeneralNotesheetOfficeOrderMember
            .AsNoTracking()
            .Where(m => m.OfficeOrderId == officeOrderId)
            .OrderBy(m => m.Id)
            .Select(m => new OfficeOrderMemberDto
            {
                Id = m.Id,
                OfficeOrderId = m.OfficeOrderId,
                EmployeeId = m.EmployeeId,
                PostedOutId = m.PostedOutId,
                InformationJson = m.InformationJson
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<OfficeOrderMemberRowsPage> GetOfficeOrderMemberRowsPagedAsync(
        List<int> orderIds,
        OfficeOrderMemberRowFilter filter,
        int pageNo,
        int pageSize,
        bool includeOptions,
        CancellationToken cancellationToken = default)
    {
        var result = new OfficeOrderMemberRowsPage();
        if (orderIds == null || orderIds.Count == 0) return result;
        filter ??= new OfficeOrderMemberRowFilter();

        var orders = _db.GeneralNotesheetOfficeOrder.AsNoTracking().Where(o => orderIds.Contains(o.Id) && !o.IsDeleted);

        // Members: the linked note sheet's reference rows, or the order's own rows when it has none.
        var pairs =
            (from o in orders
             where o.NoteSheetId != null
             join r in _db.NoteSheetReferenceEmployee on o.NoteSheetId equals (int?)r.NoteSheetId
             select new { OrderId = o.Id, r.EmployeeId, SortId = r.Id })
            .Concat(
             from o in orders
             where o.NoteSheetId == null
             join r in _db.GeneralNotesheetOfficeOrderMember on o.Id equals r.OfficeOrderId
             select new { OrderId = o.Id, r.EmployeeId, SortId = r.Id });

        // Same name resolution as vw_PendingPostingJoining (rank, member type, mother org → parent).
        var query =
            from p in pairs
            join o in _db.GeneralNotesheetOfficeOrder on p.OrderId equals o.Id
            join e in _db.EmployeeInfo on p.EmployeeId equals e.EmployeeID into ej
            from e in ej.DefaultIfEmpty()
            join rk in _db.CommonCode.Where(c => c.CodeType == "MotherOrgRank") on e.Rank equals (int?)rk.CodeId into rkj
            from rk in rkj.DefaultIfEmpty()
            join mt in _db.CommonCode.Where(c => c.CodeType == "EmployeeType") on e.MemberType equals (int?)mt.CodeId into mtj
            from mt in mtj.DefaultIfEmpty()
            join mu in _db.MotherOrg on e.LastMotherUnit equals (int?)mu.OrgId into muj
            from mu in muj.DefaultIfEmpty()
            join mp in _db.MotherOrg on mu.ParentOrg equals (int?)mp.OrgId into mpj
            from mp in mpj.DefaultIfEmpty()
            // Subject category: the note sheet's subject, or the order's own when it has none.
            let subjectId = o.NoteSheetInfo != null ? o.NoteSheetInfo.NoteSheetSubjectId : o.NoteSheetSubjectId
            join s in _db.NoteSheetSubject on subjectId equals (int?)s.Id into sj
            from s in sj.DefaultIfEmpty()
            select new MemberRow
            {
                OfficeOrderId = o.Id,
                SortId = p.SortId,
                LetterNo = o.LetterNo,
                LetterDate = o.LetterDate,
                NoteSheetId = o.NoteSheetId,
                NoteSheetNo = o.NoteSheetInfo != null ? o.NoteSheetInfo.NoteSheetNo : null,
                OrderFormat = o.OrderFormat,
                Subject = o.Subject,
                SubjectCategory = s.SubjectCategory,
                Status = o.Status,
                ApprovalStatus = o.ApprovalStatus,
                ApprovalDate = o.ApprovalDate,
                CreatedBy = o.CreatedBy,
                CreatedDate = o.CreatedDate,
                EmployeeId = p.EmployeeId,
                ServiceId = e.ServiceId,
                RabID = e.RABID,
                RankName = rk.CodeValueEN,
                FullNameEN = e.FullNameEN,
                MemberType = mt.CodeValueEN,
                MotherOrganization = mp != null ? mp.OrgNameEN : mu.OrgNameEN,
                MotherUnitName = mu.ParentOrg != null ? mu.OrgNameEN : null
            };

        // Dropdown options come from the whole (access-scoped, unfiltered) list.
        if (includeOptions)
        {
            result.LetterNos = await query.Where(r => r.LetterNo != null).Select(r => r.LetterNo).Distinct().OrderBy(v => v).ToListAsync(cancellationToken);
            result.NoteSheetNos = await query.Where(r => r.NoteSheetNo != null).Select(r => r.NoteSheetNo).Distinct().OrderBy(v => v).ToListAsync(cancellationToken);
            result.MotherOrganizations = await query.Where(r => r.MotherOrganization != null).Select(r => r.MotherOrganization).Distinct().OrderBy(v => v).ToListAsync(cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(filter.LetterNo))
            query = query.Where(r => r.LetterNo == filter.LetterNo);
        if (filter.NoteSheetNo == OfficeOrderMemberRowFilter.WithoutNoteSheet)
            query = query.Where(r => r.NoteSheetId == null);
        else if (!string.IsNullOrWhiteSpace(filter.NoteSheetNo))
            query = query.Where(r => r.NoteSheetNo == filter.NoteSheetNo);
        if (!string.IsNullOrWhiteSpace(filter.MotherOrganization))
            query = query.Where(r => r.MotherOrganization == filter.MotherOrganization);
        if (filter.OrderFormat == OfficeOrderMemberRowFilter.General)
            query = query.Where(r => r.OrderFormat == null || r.OrderFormat == "");
        else if (!string.IsNullOrWhiteSpace(filter.OrderFormat))
            query = query.Where(r => r.OrderFormat == filter.OrderFormat);
        if (filter.SubjectCategory == OfficeOrderMemberRowFilter.General)
            query = query.Where(r => r.SubjectCategory == null || r.SubjectCategory == "");
        else if (!string.IsNullOrWhiteSpace(filter.SubjectCategory))
            query = query.Where(r => r.SubjectCategory == filter.SubjectCategory);
        if (!string.IsNullOrWhiteSpace(filter.ApprovalStatus))
            query = query.Where(r => r.ApprovalStatus == filter.ApprovalStatus);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(r =>
                r.LetterNo.Contains(term) || r.NoteSheetNo.Contains(term) || r.Subject.Contains(term) ||
                r.ServiceId.Contains(term) || r.RabID.Contains(term) || r.FullNameEN.Contains(term) ||
                r.RankName.Contains(term) || r.MotherOrganization.Contains(term) || r.MotherUnitName.Contains(term));
        }

        result.Total = await query.CountAsync(cancellationToken);

        var page = pageNo < 1 ? 1 : pageNo;
        var size = pageSize < 1 ? 20 : pageSize;
        var items = await query
            .OrderByDescending(r => r.OfficeOrderId)
            .ThenBy(r => r.SortId)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        result.Items = items.Select(r => new OfficeOrderMemberRowDto
        {
            OfficeOrderId = r.OfficeOrderId,
            LetterNo = r.LetterNo,
            LetterDate = r.LetterDate.ToString("yyyy-MM-dd"),
            NoteSheetId = r.NoteSheetId,
            NoteSheetNo = r.NoteSheetNo,
            OrderFormat = r.OrderFormat,
            Subject = r.Subject,
            SubjectCategory = r.SubjectCategory,
            Status = r.Status,
            ApprovalStatus = r.ApprovalStatus,
            ApprovalDate = r.ApprovalDate,
            CreatedBy = r.CreatedBy,
            CreatedDate = r.CreatedDate,
            EmployeeId = r.EmployeeId,
            ServiceId = r.ServiceId,
            RabID = r.RabID,
            RankName = r.RankName,
            FullNameEN = r.FullNameEN,
            MemberType = r.MemberType,
            MotherOrganization = r.MotherOrganization,
            MotherUnitName = r.MotherUnitName
        }).ToList();
        return result;
    }

    /// <summary>Flat SQL-side row for the member-wise list; filtered and paged before materializing.</summary>
    private sealed class MemberRow
    {
        public int OfficeOrderId { get; set; }
        public int SortId { get; set; }
        public string LetterNo { get; set; }
        public DateOnly LetterDate { get; set; }
        public int? NoteSheetId { get; set; }
        public string NoteSheetNo { get; set; }
        public string OrderFormat { get; set; }
        public string Subject { get; set; }
        public string SubjectCategory { get; set; }
        public string Status { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTimeOffset? ApprovalDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public int EmployeeId { get; set; }
        public string ServiceId { get; set; }
        public string RabID { get; set; }
        public string RankName { get; set; }
        public string FullNameEN { get; set; }
        public string MemberType { get; set; }
        public string MotherOrganization { get; set; }
        public string MotherUnitName { get; set; }
    }

    /// <summary>Copy the note-sheet style inputs onto an order without a note sheet.</summary>
    private static void ApplyOwnFields(GeneralNotesheetOfficeOrder master, OfficeOrderOwnFields f)
    {
        master.NoteSheetSubjectId = f.NoteSheetSubjectId > 0 ? f.NoteSheetSubjectId : null;   // null → subject written by hand
        master.EmployeeTypeIds = string.IsNullOrWhiteSpace(f.EmployeeTypeIds) ? null : f.EmployeeTypeIds.Trim();
        master.ShowMembersTable = f.ShowMembersTable ?? true;
        master.OrderFormat = OrderFormat.Normalize(f.OrderFormat);
        master.UnitId = f.UnitId;
        master.WingBattalionId = f.WingBattalionId;
        master.BranchId = f.BranchId;
        master.SubBranchId = f.SubBranchId;
        master.SectionId = f.SectionId;
        master.SubSectionId = f.SubSectionId;
    }

    /// <summary>
    /// Make master.Members match the given list (keyed by EmployeeId): drop the missing,
    /// refresh the kept, add the new. Duplicate employee ids keep the first row.
    /// </summary>
    private static void SyncMembers(GeneralNotesheetOfficeOrder master, List<OfficeOrderMemberInput> input, string user, DateTimeOffset now)
    {
        var wanted = (input ?? new List<OfficeOrderMemberInput>())
            .Where(m => m != null && m.EmployeeId > 0)
            .GroupBy(m => m.EmployeeId)
            .Select(g => g.First())
            .ToList();
        var wantedIds = wanted.Select(m => m.EmployeeId).ToHashSet();

        foreach (var gone in master.Members.Where(m => !wantedIds.Contains(m.EmployeeId)).ToList())
            master.Members.Remove(gone);

        foreach (var w in wanted)
        {
            var row = master.Members.FirstOrDefault(m => m.EmployeeId == w.EmployeeId);
            if (row == null)
            {
                master.Members.Add(new GeneralNotesheetOfficeOrderMember
                {
                    EmployeeId = w.EmployeeId,
                    PostedOutId = w.PostedOutId,
                    InformationJson = w.InformationJson,
                    CreatedBy = user,
                    CreatedDate = now,
                    LastUpdatedBy = user,
                    Lastupdate = now
                });
            }
            else
            {
                row.PostedOutId = w.PostedOutId;
                row.InformationJson = w.InformationJson;
                row.LastUpdatedBy = user;
                row.Lastupdate = now;
            }
        }
    }

    public async Task<ResultViewModel> ApproveOfficeOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.GeneralNotesheetOfficeOrder
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Office Order not found." };
        if (master.ApprovalStatus == ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Office Order is already approved." };

        var now = DateTimeOffset.UtcNow;
        master.ApprovalStatus = ApprovalStatus.Approve;
        master.ApprovalNote = approvalNote;
        master.ApprovalDate = now;
        // Freeze the approver's identity at sign time so the signature block never drifts.
        master.ApprovalSignatorySnapshot = await SignatorySnapshotResolver.ResolveJsonAsync(_db, master.ApprovalEmployeeId, now, cancellationToken);
        master.LastUpdatedBy = approvedBy ?? "system";
        master.Lastupdate = now;

        // Promotion note sheet → promotion history + rank changes are only tracked here, so the
        // single SaveChanges below commits them together with the approval (all or nothing).
        var promotion = await ApplyPromotionAsync(master, master.LastUpdatedBy, now, cancellationToken);
        // RTU subject → members flagged IsRTU, committed by the same SaveChanges.
        var rtu = await ApplyRtuAsync(master, master.LastUpdatedBy, now, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);

        // Clearance (General) office order approved → mark the involved officers'
        // permanent posting MO records: ClearanceGiven = true, ClearanceGivenDate is
        // the office order's approval date. Only officer members are updated.
        try { await SyncClearanceGivenMoRecordsAsync(master, now, cancellationToken); } catch { /* non-critical side-effect */ }

        // Formal/Clearance order → stamp the order's format onto each posted-out member's record.
        try { await SyncOrderFormatMoRecordsAsync(master, cancellationToken); } catch { /* non-critical side-effect */ }

        var description = "Office Order approved successfully.";
        if (promotion != null)
            description += $" Promotion applied: {promotion.Applied}; already on promoted rank: {promotion.AlreadyOnRank}"
                         + $"; missing promoted rank (not updated): {promotion.RankMismatch}.";
        if (rtu != null)
            description += $" Marked RTU: {rtu.RtuMarked}; already RTU: {rtu.AlreadyRtu}.";

        return new ResultViewModel { StatusCode = 200, Description = description, Data = (object)promotion ?? rtu };
    }

    public async Task<ResultViewModel> SetShowMembersTableAsync(int id, bool showMembersTable, string updatedBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.GeneralNotesheetOfficeOrder
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Office Order not found." };
        if (master.ApprovalStatus == ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot change an approved Office Order." };

        master.ShowMembersTable = showMembersTable;
        master.LastUpdatedBy = updatedBy ?? "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = showMembersTable ? "Members table shown." : "Members table hidden." };
    }

    public async Task<ResultViewModel> CancelOfficeOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.GeneralNotesheetOfficeOrder
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Office Order not found." };
        if (master.ApprovalStatus == ApprovalStatus.Cancel)
            return new ResultViewModel { StatusCode = 400, Description = "Office Order is already cancelled." };

        master.ApprovalStatus = ApprovalStatus.Cancel;
        master.CancelReason = cancelReason;
        master.ApprovalDate = DateTimeOffset.UtcNow;
        master.LastUpdatedBy = cancelledBy ?? "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Office Order cancelled successfully." };
    }

    public sealed class PromotionApplyResult
    {
        public int Applied { get; set; }
        public int AlreadyOnRank { get; set; }
        public int RankMismatch { get; set; }
        public List<int> MismatchEmployeeIds { get; } = new();
    }

    /// <summary>
    /// Office order of a final-approved Promotion note sheet approved → for every member insert a
    /// PromotionInfo row and set EmployeeInfo.Rank to that member's promoted rank. Changes are only
    /// tracked; the caller's SaveChanges commits them. A member is skipped when the promotion is
    /// already in place (rank manually updated, or a history row for this order exists), or when no
    /// promoted rank is resolved for that member. Returns null when the order is not a promotion
    /// order. Orders without a note sheet carry no promotion inputs → ignored.
    /// </summary>
    private async Task<PromotionApplyResult> ApplyPromotionAsync(GeneralNotesheetOfficeOrder order, string user,
        DateTimeOffset now, CancellationToken ct)
    {
        if (!order.NoteSheetId.HasValue) return null;
        var noteSheetId = order.NoteSheetId.Value;

        var noteSheet = await _db.NoteSheetInfo.AsNoTracking()
            .Where(n => n.NoteSheetId == noteSheetId && !n.IsDeleted)
            .Select(n => new
            {
                n.NoteSheetSubjectId,
                n.CurrentStatus,
                n.FinalApprovalStatus,
                n.PromotionPromotedRankId
            })
            .FirstOrDefaultAsync(ct);
        if (noteSheet == null
            || noteSheet.CurrentStatus != NoteSheetCurrentStatus.FinalApproval
            || noteSheet.FinalApprovalStatus != ApprovalStatus.Approve)
            return null;

        var isPromotionSubject = await _db.NoteSheetSubject.AsNoTracking()
            .AnyAsync(s => s.Id == noteSheet.NoteSheetSubjectId && s.SubjectCategory == SubjectCategory.Promotion, ct);
        if (!isPromotionSubject) return null;

        // The promoted rank is now per-member (from the members table); legacy note sheets fall
        // back to the single note-sheet-level value. The promotion date is the office order's
        // approval date — it is no longer stored on the note sheet.
        var legacyPromotedRank = noteSheet.PromotionPromotedRankId;
        var promotionDate = DateOnly.FromDateTime(now.UtcDateTime.Date);

        var refRows = await _db.NoteSheetReferenceEmployee.AsNoTracking()
            .Where(r => r.NoteSheetId == noteSheetId)
            .Select(r => new { r.EmployeeId, r.InformationJson })
            .ToListAsync(ct);

        var result = new PromotionApplyResult();
        if (refRows.Count == 0) return result;

        var employeeIds = refRows.Select(r => r.EmployeeId).Distinct().ToList();
        var employees = await _db.EmployeeInfo
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(ct);

        var promotedByEmployee = new Dictionary<int, int>();
        foreach (var r in refRows)
        {
            if (TryParsePromotedRankId(r.InformationJson, out var perMember))
                promotedByEmployee[r.EmployeeId] = perMember;
        }

        // History already recording this promotion for the same order (never write it twice).
        var alreadyRecorded = (await _db.PromotionInfo.AsNoTracking()
                .Where(p => employeeIds.Contains(p.EmployeeID) && p.SourceOfficeOrderId == order.Id)
                .Select(p => p.EmployeeID)
                .ToListAsync(ct))
            .ToHashSet();

        // A later promotion already on file must keep deciding the current rank.
        var hasLaterPromotion = (await _db.PromotionInfo.AsNoTracking()
                .Where(p => employeeIds.Contains(p.EmployeeID)
                            && p.PromotedRank != null && p.PromotedDate > promotionDate)
                .Select(p => p.EmployeeID)
                .ToListAsync(ct))
            .ToHashSet();

        foreach (var emp in employees)
        {
            var promotedRank = promotedByEmployee.TryGetValue(emp.EmployeeID, out var perMemberRank)
                ? perMemberRank
                : legacyPromotedRank;
            if (promotedRank == null)
            {
                result.RankMismatch++;
                result.MismatchEmployeeIds.Add(emp.EmployeeID);
                continue;
            }

            // Promoted rank already set / recorded manually → nothing to do.
            if (emp.Rank == promotedRank || alreadyRecorded.Contains(emp.EmployeeID))
            {
                result.AlreadyOnRank++;
                continue;
            }

            _db.PromotionInfo.Add(new PromotionInfo
            {
                EmployeeID = emp.EmployeeID,
                PreviousRank = emp.Rank,
                PromotedRank = promotedRank,
                PromotedDate = promotionDate,
                Remarks = $"Office Order: {order.LetterNo}",
                IsActive = true,
                SourceNoteSheetId = noteSheetId,
                SourceOfficeOrderId = order.Id,
                CreatedBy = user,
                CreatedDate = now,
                LastUpdatedBy = user,
                Lastupdate = now
            });

            if (!hasLaterPromotion.Contains(emp.EmployeeID))
            {
                emp.Rank = promotedRank;
                emp.LastUpdatedBy = user;
                emp.Lastupdate = now;
            }

            result.Applied++;
        }

        return result;
    }

    /// <summary>
    /// Read the per-member promoted rank id from a member's InformationJson
    /// (<c>{ "values": { "promotedRankId": 123 } }</c>). False when absent or unparseable.
    /// </summary>
    private static bool TryParsePromotedRankId(string informationJson, out int rankId)
    {
        rankId = 0;
        if (string.IsNullOrWhiteSpace(informationJson)) return false;
        try
        {
            using var doc = JsonDocument.Parse(informationJson);
            if (!doc.RootElement.TryGetProperty("values", out var values) || values.ValueKind != JsonValueKind.Object)
                return false;
            if (!values.TryGetProperty("promotedRankId", out var prop)) return false;
            if (prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out var n))
            {
                rankId = n;
                return n > 0;
            }
            if (prop.ValueKind == JsonValueKind.String && int.TryParse(prop.GetString(), out var s))
            {
                rankId = s;
                return s > 0;
            }
            return false;
        }
        catch { return false; }
    }

    public sealed class RtuApplyResult
    {
        public int RtuMarked { get; set; }
        public int AlreadyRtu { get; set; }
    }

    /// <summary>
    /// Office order of an RTU-category subject approved → every member gets EmployeeInfo.IsRTU = true
    /// (with the order's approval date and id). One-way: the flag is never cleared, and members already
    /// marked keep their original RTU date/order. Works for orders with and without a note sheet.
    /// Changes are only tracked; the caller's SaveChanges commits them. Returns null when the order's
    /// subject is not RTU.
    /// </summary>
    private async Task<RtuApplyResult> ApplyRtuAsync(GeneralNotesheetOfficeOrder order, string user,
        DateTimeOffset now, CancellationToken ct)
    {
        int? subjectId;
        List<int> employeeIds;
        if (order.NoteSheetId.HasValue)
        {
            var noteSheetId = order.NoteSheetId.Value;
            var noteSheet = await _db.NoteSheetInfo.AsNoTracking()
                .Where(n => n.NoteSheetId == noteSheetId && !n.IsDeleted)
                .Select(n => new { n.NoteSheetSubjectId, n.CurrentStatus, n.FinalApprovalStatus })
                .FirstOrDefaultAsync(ct);
            if (noteSheet == null
                || noteSheet.CurrentStatus != NoteSheetCurrentStatus.FinalApproval
                || noteSheet.FinalApprovalStatus != ApprovalStatus.Approve)
                return null;
            subjectId = noteSheet.NoteSheetSubjectId;
            employeeIds = await _db.NoteSheetReferenceEmployee.AsNoTracking()
                .Where(r => r.NoteSheetId == noteSheetId)
                .Select(r => r.EmployeeId)
                .Distinct()
                .ToListAsync(ct);
        }
        else
        {
            subjectId = order.NoteSheetSubjectId;
            employeeIds = await _db.GeneralNotesheetOfficeOrderMember.AsNoTracking()
                .Where(r => r.OfficeOrderId == order.Id)
                .Select(r => r.EmployeeId)
                .Distinct()
                .ToListAsync(ct);
        }

        if (subjectId is not > 0) return null;
        var isRtuSubject = await _db.NoteSheetSubject.AsNoTracking()
            .AnyAsync(s => s.Id == subjectId && s.SubjectCategory == SubjectCategory.RTU, ct);
        if (!isRtuSubject) return null;

        var result = new RtuApplyResult();
        if (employeeIds.Count == 0) return result;

        var employees = await _db.EmployeeInfo
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(ct);

        var rtuDate = DateOnly.FromDateTime(now.UtcDateTime.Date);
        foreach (var emp in employees)
        {
            if (emp.IsRTU)
            {
                result.AlreadyRtu++;
                continue;
            }

            emp.IsRTU = true;
            emp.RTUDate = rtuDate;
            emp.RTUOfficeOrderId = order.Id;
            emp.LastUpdatedBy = user;
            emp.Lastupdate = now;
            result.RtuMarked++;
        }

        return result;
    }

    private static string ToBanglaDigits(string s) =>
        string.Concat(s.Select(c => c >= '0' && c <= '9' ? (char)(0x09E6 + (c - '0')) : c));

    /// <summary>
    /// Subject and posted-out members come from the linked note sheet, or — for an order
    /// without a note sheet — from the order's own NoteSheetSubjectId and member rows.
    /// </summary>
    private async Task SyncClearanceGivenMoRecordsAsync(GeneralNotesheetOfficeOrder order, DateTimeOffset approvalDate, CancellationToken ct)
    {
        int subjectId;
        List<int> refRows;
        if (order.NoteSheetId.HasValue)
        {
            var noteSheetId = order.NoteSheetId.Value;
            subjectId = await _db.NoteSheetInfo.AsNoTracking()
                .Where(n => n.NoteSheetId == noteSheetId && n.NoteSheetSubjectId.HasValue)
                .Select(n => n.NoteSheetSubjectId!.Value)
                .FirstOrDefaultAsync(ct);
            if (subjectId == 0) return;
            refRows = await _db.NoteSheetReferenceEmployee.AsNoTracking()
                .Where(r => r.NoteSheetId == noteSheetId && r.PostedOutId.HasValue)
                .Select(r => r.PostedOutId!.Value)
                .ToListAsync(ct);
        }
        else
        {
            subjectId = order.NoteSheetSubjectId ?? 0;
            if (subjectId == 0) return;
            refRows = await _db.GeneralNotesheetOfficeOrderMember.AsNoTracking()
                .Where(r => r.OfficeOrderId == order.Id && r.PostedOutId.HasValue)
                .Select(r => r.PostedOutId!.Value)
                .ToListAsync(ct);
        }

        var subjectCategory = await _db.NoteSheetSubject.AsNoTracking()
            .Where(s => s.Id == subjectId)
            .Select(s => s.SubjectCategory)
            .FirstOrDefaultAsync(ct);
        if (subjectCategory != SubjectCategory.Clearance) return;
        if (refRows.Count == 0) return;

        var officerTypeIds = await _db.CommonCode.AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status
                        && c.CodeValueEN != null && c.CodeValueEN.Trim().ToLower() == "officer")
            .Select(c => c.CodeId)
            .ToListAsync(ct);
        if (officerTypeIds.Count == 0) return;
        var officerIdSet = officerTypeIds.ToHashSet();

        var moRecords = await _db.PermanentPostingMORecord
            .Where(r => refRows.Contains(r.Id))
            .ToListAsync(ct);

        var employeeIds = moRecords.Where(r => r.PostedOutEmployeeId.HasValue)
                                   .Select(r => r.PostedOutEmployeeId!.Value)
                                   .Distinct()
                                   .ToList();
        var officerEmployeeIds = new HashSet<int>();
        if (employeeIds.Count > 0)
        {
            var empMemberTypes = await _db.EmployeeInfo.AsNoTracking()
                .Where(e => employeeIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, e.MemberType })
                .ToListAsync(ct);
            foreach (var e in empMemberTypes)
                if (e.MemberType.HasValue && officerIdSet.Contains(e.MemberType.Value))
                    officerEmployeeIds.Add(e.EmployeeID);
        }

        bool updated = false;
        var clearanceGivenDate = DateOnly.FromDateTime(approvalDate.UtcDateTime.Date);
        foreach (var mo in moRecords)
        {
            if (!mo.PostedOutEmployeeId.HasValue) continue;
            if (!officerEmployeeIds.Contains(mo.PostedOutEmployeeId.Value)) continue;

            mo.ClearanceGiven = true;
            mo.ClearanceGivenDate = clearanceGivenDate;
            updated = true;
        }

        if (updated)
            await _db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Stamp the office order's Formal/Clearance format onto every linked posted-out
    /// member's record. Runs for orders carrying an OrderFormat (Formal/Clearance),
    /// which only happens for orders generated without a note sheet.
    /// </summary>
    private async Task SyncOrderFormatMoRecordsAsync(GeneralNotesheetOfficeOrder order, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(order.OrderFormat)) return;

        List<int> refRows;
        if (order.NoteSheetId.HasValue)
        {
            refRows = await _db.NoteSheetReferenceEmployee.AsNoTracking()
                .Where(r => r.NoteSheetId == order.NoteSheetId.Value && r.PostedOutId.HasValue)
                .Select(r => r.PostedOutId!.Value)
                .ToListAsync(ct);
        }
        else
        {
            refRows = await _db.GeneralNotesheetOfficeOrderMember.AsNoTracking()
                .Where(r => r.OfficeOrderId == order.Id && r.PostedOutId.HasValue)
                .Select(r => r.PostedOutId!.Value)
                .ToListAsync(ct);
        }

        if (refRows.Count == 0) return;

        var moRecords = await _db.PermanentPostingMORecord
            .Where(r => refRows.Contains(r.Id))
            .ToListAsync(ct);

        foreach (var mo in moRecords)
            mo.OrderFormat = order.OrderFormat;

        await _db.SaveChangesAsync(ct);
    }
}
