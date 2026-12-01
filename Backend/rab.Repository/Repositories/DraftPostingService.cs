using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class DraftPostingService : IDraftPostingService
{
    private readonly Entity _db;

    public DraftPostingService(Entity db)
    {
        _db = db;
    }

    public async Task<DraftPostingList> AddToDraftNewPostingListAsync(
        List<DraftPostingListMember> members,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        if (members == null || members.Count == 0)
            throw new ArgumentException("At least one member required.");

        var listNo = $"NP-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var listDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var list = new DraftPostingList
        {
            ListNo = listNo,
            ListDate = listDate,
            PostingType = "New",
            CreatedBy = createdBy,
            CreatedDate = DateTimeOffset.UtcNow
        };
        _db.DraftPostingList.Add(list);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var m in members)
        {
            m.DraftPostingListId = list.Id;
            _db.DraftPostingListMember.Add(m);
        }
        await _db.SaveChangesAsync(cancellationToken);
        return list;
    }

    public async Task<DraftPostingNoteSheet> CreateDraftNewPostingNoteSheetFromListAsync(
        int draftListId,
        string postingType,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        var members = await _db.DraftPostingListMember
            .Where(x => x.DraftPostingListId == draftListId)
            .ToListAsync(cancellationToken);

        if (members.Count == 0)
            throw new InvalidOperationException("Draft list has no members.");

        var noteSheetNo = $"{postingType}-NS-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var noteSheetDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var sheet = new DraftPostingNoteSheet
        {
            NoteSheetNo = noteSheetNo,
            NoteSheetDate = noteSheetDate,
            DraftPostingListId = draftListId,
            PostingType = postingType,
            Status = "Draft",
            CreatedBy = createdBy,
            CreatedDate = DateTimeOffset.UtcNow
        };
        _db.DraftPostingNoteSheet.Add(sheet);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var m in members)
        {
            _db.DraftPostingNoteSheetMember.Add(new DraftPostingNoteSheetMember
            {
                DraftPostingNoteSheetId = sheet.Id,
                EmployeeId = m.EmployeeId,
                ServiceId = m.ServiceId,
                RabId = m.RabId,
                FullNameEN = m.FullNameEN,
                RankName = m.RankName,
                CorpsName = m.CorpsName,
                TradeName = m.TradeName,
                MotherUnitName = m.MotherUnitName,
                JoiningDate = m.JoiningDate
            });
        }

        _db.DraftPostingListMember.RemoveRange(members);
        await _db.SaveChangesAsync(cancellationToken);

        return sheet;
    }

    public async Task<List<DraftPostingListDto>> GetDraftNewPostingListsAsync(CancellationToken cancellationToken = default)
    {
        var lists = await _db.DraftPostingList
            .Where(x => x.PostingType == "New")
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync(cancellationToken);

        var result = new List<DraftPostingListDto>();
        foreach (var l in lists)
        {
            var members = await _db.DraftPostingListMember
                .Where(x => x.DraftPostingListId == l.Id)
                .ToListAsync(cancellationToken);
            result.Add(new DraftPostingListDto
            {
                Id = l.Id,
                ListNo = l.ListNo,
                ListDate = l.ListDate.ToString("yyyy-MM-dd"),
                PostingType = l.PostingType,
                Members = members.Select(MapMember).ToList()
            });
        }
        return result;
    }

    public async Task<List<DraftPostingNoteSheetDto>> GetDraftNewPostingNoteSheetsAsync(string postingType, string status = null, CancellationToken cancellationToken = default)
    {
        var query = _db.DraftPostingNoteSheet
            .Where(x => x.PostingType == postingType);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.Status == status);

        var sheets = await query.OrderByDescending(x => x.CreatedDate).ToListAsync(cancellationToken);
        var result = new List<DraftPostingNoteSheetDto>();
        foreach (var s in sheets)
        {
            var members = await _db.DraftPostingNoteSheetMember
                .Where(x => x.DraftPostingNoteSheetId == s.Id)
                .ToListAsync(cancellationToken);
            result.Add(new DraftPostingNoteSheetDto
            {
                Id = s.Id,
                NoteSheetNo = s.NoteSheetNo,
                NoteSheetDate = s.NoteSheetDate.ToString("yyyy-MM-dd"),
                DraftPostingListId = s.DraftPostingListId,
                PostingType = s.PostingType,
                Status = s.Status,
                Members = members.Select(MapNoteSheetMember).ToList()
            });
        }
        return result;
    }

    public async Task<DraftPostingNoteSheetDto> GetDraftPostingNoteSheetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var sheet = await _db.DraftPostingNoteSheet.FindAsync(new object[] { id }, cancellationToken);
        if (sheet == null) return null;

        var members = await _db.DraftPostingNoteSheetMember
            .Where(x => x.DraftPostingNoteSheetId == id)
            .ToListAsync(cancellationToken);

        return new DraftPostingNoteSheetDto
        {
            Id = sheet.Id,
            NoteSheetNo = sheet.NoteSheetNo,
            NoteSheetDate = sheet.NoteSheetDate.ToString("yyyy-MM-dd"),
            DraftPostingListId = sheet.DraftPostingListId,
            PostingType = sheet.PostingType,
            Status = sheet.Status,
            Members = members.Select(MapNoteSheetMember).ToList()
        };
    }

    public async Task<List<EmployeePostingFlowStatusDto>> GetEmployeePostingFlowStatusAsync(List<int> employeeIds, string postingType, CancellationToken cancellationToken = default)
    {
        if (employeeIds == null || employeeIds.Count == 0)
            return new List<EmployeePostingFlowStatusDto>();

        var inNoteSheet = await _db.DraftPostingNoteSheetMember
            .Where(x => employeeIds.Contains(x.EmployeeId))
            .Join(_db.DraftPostingNoteSheet, m => m.DraftPostingNoteSheetId, s => s.Id, (m, s) => new { m.EmployeeId, s.PostingType })
            .Where(x => x.PostingType == postingType)
            .Select(x => x.EmployeeId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var inDraftList = await _db.DraftPostingListMember
            .Where(x => employeeIds.Contains(x.EmployeeId))
            .Join(_db.DraftPostingList, m => m.DraftPostingListId, l => l.Id, (m, l) => new { m.EmployeeId, l.PostingType })
            .Where(x => x.PostingType == postingType)
            .Select(x => x.EmployeeId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var result = new List<EmployeePostingFlowStatusDto>();
        foreach (var eid in employeeIds)
        {
            var status = inNoteSheet.Contains(eid) ? "NoteSheetInProcess"
                : inDraftList.Contains(eid) ? "PostingInProcess"
                : "None";
            result.Add(new EmployeePostingFlowStatusDto { EmployeeId = eid, Status = status });
        }
        return result;
    }

    public async Task<EmployeePostingProcessingStatusDto> GetEmployeePostingProcessingStatusAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var row = await _db.VwEmployeePostingProcessingStatus
            .Where(x => x.EmployeeId == employeeId)
            .FirstOrDefaultAsync(cancellationToken);

        if (row == null)
        {
            return new EmployeePostingProcessingStatusDto
            {
                EmployeeId = employeeId
            };
        }

        return new EmployeePostingProcessingStatusDto
        {
            EmployeeId = row.EmployeeId,
            NewPostingStep = row.NewPostingStep,
            NewPostingNoteSheetNo = row.NewPostingNoteSheetNo,
            NewPostingNoteSheetStatus = row.NewPostingNoteSheetStatus,
            InterPostingStep = row.InterPostingStep,
            InterPostingNoteSheetNo = row.InterPostingNoteSheetNo,
            InterPostingNoteSheetStatus = row.InterPostingNoteSheetStatus,
            NewPostingForceOrderGenerated = row.NewPostingForceOrderGenerated,
            NewPostingForceOrderApproved = row.NewPostingForceOrderApproved,
            NewPostingOrderReceived = row.NewPostingOrderReceived,
            InterPostingForceOrderGenerated = row.InterPostingForceOrderGenerated,
            InterPostingForceOrderApproved = row.InterPostingForceOrderApproved,
            InterPostingOrderReceived = row.InterPostingOrderReceived
        };
    }

    private static PostingMemberDto MapMember(DraftPostingListMember m)
    {
        return new PostingMemberDto
        {
            EmployeeId = m.EmployeeId,
            ServiceId = m.ServiceId,
            RabId = m.RabId,
            FullNameEN = m.FullNameEN,
            RankName = m.RankName,
            CorpsName = m.CorpsName,
            TradeName = m.TradeName,
            MotherUnitName = m.MotherUnitName,
            JoiningDate = m.JoiningDate?.ToString("yyyy-MM-dd"),
            TransferUnitId = null,
            TransferUnitName = null
        };
    }

    private static PostingMemberDto MapNoteSheetMember(DraftPostingNoteSheetMember m)
    {
        return new PostingMemberDto
        {
            EmployeeId = m.EmployeeId,
            ServiceId = m.ServiceId,
            RabId = m.RabId,
            FullNameEN = m.FullNameEN,
            RankName = m.RankName,
            CorpsName = m.CorpsName,
            TradeName = m.TradeName,
            MotherUnitName = m.MotherUnitName,
            RabUnit = m.RabUnit,
            JoiningDate = m.JoiningDate?.ToString("yyyy-MM-dd"),
            HomeDistrictName = m.HomeDistrictName,
            TransferUnitId = m.TransferUnitId,
            TransferUnitName = m.TransferUnitName
        };
    }
}
