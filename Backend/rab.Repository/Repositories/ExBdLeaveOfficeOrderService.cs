using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using rab.Model.Enums;
using ViewModels;

namespace Repositories;

public class ExBdLeaveOfficeOrderService : IExBdLeaveOfficeOrderService
{
    private readonly Entity _db;

    public ExBdLeaveOfficeOrderService(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> CreateOfficeOrderAsync(
        string letterNo,
        string letterDate,
        int noteSheetId,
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
        int? approvalEmployeeId = null)
    {
        if (noteSheetId <= 0)
            return new ResultViewModel { StatusCode = 400, Description = "NoteSheet ID is required." };
        if (!DateOnly.TryParse(letterDate, out var parsedDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid letter date." };

        var noteSheet = await _db.NoteSheetInfo
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.NoteSheetId == noteSheetId, cancellationToken);
        if (noteSheet == null)
            return new ResultViewModel { StatusCode = 404, Description = "NoteSheet not found." };

        // Auto-generate LetterNo from PostingOrderNumberConfig if not provided
        var generatedNo = letterNo?.Trim();
        if (string.IsNullOrWhiteSpace(generatedNo))
        {
            var config = postingOrderNumberConfigId.HasValue && postingOrderNumberConfigId.Value > 0
                ? await _db.PostingOrderNumberConfig
                    .FirstOrDefaultAsync(c => c.ConfigId == postingOrderNumberConfigId.Value && c.Status, cancellationToken)
                : await _db.PostingOrderNumberConfig
                    .FirstOrDefaultAsync(c => c.PostingType == PostingType.ExBdLeave && c.Status, cancellationToken);
            if (config == null)
                return new ResultViewModel { StatusCode = 400, Description = "Number config not found for ExBdLeave type." };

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

            var isBangla = noteSheet.TextType == 1;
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

        var master = new ExBdLeaveOfficeOrder
        {
            LetterNo = generatedNo,
            LetterDate = parsedDate,
            NoteSheetId = noteSheetId,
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
        _db.ExBdLeaveOfficeOrder.Add(master);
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
        int? approvalEmployeeId = null)
    {
        var master = await _db.ExBdLeaveOfficeOrder
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Office Order not found." };
        if (master.ApprovalStatus == ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot update an approved Office Order." };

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

    public async Task<List<ExBdLeaveOfficeOrderDto>> GetOfficeOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await (from m in _db.ExBdLeaveOfficeOrder.AsNoTracking()
                      join ns in _db.NoteSheetInfo on m.NoteSheetId equals ns.NoteSheetId into nsJoin
                      from ns in nsJoin.DefaultIfEmpty()
                      join app in _db.ExBdLeaveApplication on ns.ExBdLeaveApplicationId equals app.ExBdLeaveApplicationId into appJoin
                      from app in appJoin.DefaultIfEmpty()
                      join emp in _db.EmployeeInfo on app.ApplicantEmployeeId equals emp.EmployeeID into empJoin
                      from emp in empJoin.DefaultIfEmpty()
                      join px in _db.CommonCode.Where(c => c.CodeType == "Prefix") on emp.Prefix equals (int?)px.CodeId into pxJoin
                      from px in pxJoin.DefaultIfEmpty()
                      where !m.IsDeleted
                      orderby m.Id descending
                      select new ExBdLeaveOfficeOrderDto
                      {
                          Id = m.Id,
                          LetterNo = m.LetterNo,
                          LetterDate = m.LetterDate.ToString("yyyy-MM-dd"),
                          NoteSheetId = m.NoteSheetId,
                          NoteSheetNo = ns != null ? ns.NoteSheetNo : null,
                          EmployeeTypeIds = ns != null ? ns.EmployeeTypeIds : null,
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
                          ApprovalDate = m.ApprovalDate,
                          ApplicantName = emp != null ? emp.FullNameEN : null,
                          ApplicantPrefix = px != null ? px.CodeValueEN : null,
                          ApplicantServiceId = emp != null ? emp.ServiceId : null
                      }).ToListAsync(cancellationToken);
    }

    public async Task<ExBdLeaveOfficeOrderWithDetailsDto> GetOfficeOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.VwExBdLeaveOfficeOrderDetails
            .AsNoTracking()
            .Where(v => v.Id == id && !v.IsDeleted)
            .Select(v => new ExBdLeaveOfficeOrderWithDetailsDto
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
                // NoteSheet content
                NsMainText = v.NsMainText,
                NsNote = v.NsNote,
                NsParagraphText = v.NsParagraphText,
                // Application info
                AppEmployeeName = v.AppEmployeeName,
                AppEmployeeNameBN = v.AppEmployeeNameBN,
                AppEmployeeRabId = v.AppEmployeeRabId,
                AppEmployeeServiceId = v.AppEmployeeServiceId,
                AppEmployeeRank = v.AppEmployeeRank,
                AppEmployeeRankBN = v.AppEmployeeRankBN,
                AppVisitTypeName = v.AppVisitTypeName,
                AppVisitTypeNameBN = v.AppVisitTypeNameBN,
                AppFromDate = v.AppFromDate.HasValue ? v.AppFromDate.Value.ToString("yyyy-MM-dd") : null,
                AppToDate = v.AppToDate.HasValue ? v.AppToDate.Value.ToString("yyyy-MM-dd") : null,
                AppTotalDays = v.AppTotalDays,
                AppCountriesDisplay = v.AppCountriesDisplay,
                AppCountriesDisplayBN = v.AppCountriesDisplayBN,
                AppFamilyMembersDisplay = v.AppFamilyMembersDisplay,
                AppEmployeeRabUnit = v.AppEmployeeRabUnit,
                AppEmployeeRabUnitBN = v.AppEmployeeRabUnitBN,
                // Approval person details
                ApprovalEmployeeName = v.ApprovalEmployeeName,
                ApprovalEmployeeNameBN = v.ApprovalEmployeeNameBN,
                ApprovalEmployeeRank = v.ApprovalEmployeeRank,
                ApprovalEmployeeRankBN = v.ApprovalEmployeeRankBN,
                ApprovalEmployeeAppointment = v.ApprovalEmployeeAppointment,
                ApprovalEmployeeAppointmentBN = v.ApprovalEmployeeAppointmentBN,
                ApprovalEmployeeRabUnit = v.ApprovalEmployeeRabUnit,
                ApprovalEmployeeRabUnitBN = v.ApprovalEmployeeRabUnitBN,
                ApprovalEmployeeEmail = v.ApprovalEmployeeEmail,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultViewModel> ApproveOfficeOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.ExBdLeaveOfficeOrder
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

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Office Order approved successfully." };
    }

    public async Task<ResultViewModel> CancelOfficeOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.ExBdLeaveOfficeOrder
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

    private static string ToBanglaDigits(string s) =>
        string.Concat(s.Select(c => c >= '0' && c <= '9' ? (char)(0x09E6 + (c - '0')) : c));
}
