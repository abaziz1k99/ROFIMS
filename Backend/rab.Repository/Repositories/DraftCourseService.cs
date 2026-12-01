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

public class DraftCourseService : IDraftCourseService
{
    private readonly Entity _db;

    public DraftCourseService(Entity db)
    {
        _db = db;
    }

    public async Task<DraftCourseList> AddToDraftCourseListAsync(
        string courseNo,
        List<DraftCourseListMember> members,
        int? courseNameId,
        string createdBy,
        DateOnly? dateFrom = null,
        DateOnly? dateTo = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(courseNo))
            throw new ArgumentException("CourseNo is required.");
        if (members == null || members.Count == 0)
            throw new ArgumentException("At least one member required.");

        var listNo = courseNo.Trim();
        var exists = await _db.DraftCourseList
            .AsNoTracking()
            .AnyAsync(l => l.ListNo == listNo, cancellationToken);
        if (exists)
            throw new InvalidOperationException($"CourseNo '{listNo}' already exists. Please enter a unique CourseNo.");

        var listDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var list = new DraftCourseList
        {
            ListNo = listNo,
            ListDate = listDate,
            CourseNameId = courseNameId,
            DateFrom = dateFrom,
            DateTo = dateTo,
            CreatedBy = createdBy,
            CreatedDate = DateTimeOffset.UtcNow
        };
        _db.DraftCourseList.Add(list);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var m in members)
        {
            m.DraftCourseListId = list.Id;
            _db.DraftCourseListMember.Add(m);
        }
        await _db.SaveChangesAsync(cancellationToken);
        return list;
    }

    public async Task RemoveMembersFromDraftAsync(int draftListId, IEnumerable<int> employeeIds, CancellationToken cancellationToken = default)
    {
        var ids = employeeIds?.ToHashSet() ?? new HashSet<int>();
        if (ids.Count == 0) return;
        var toRemove = await _db.DraftCourseListMember
            .Where(m => m.DraftCourseListId == draftListId && ids.Contains(m.EmployeeId))
            .ToListAsync(cancellationToken);
        _db.DraftCourseListMember.RemoveRange(toRemove);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddMembersToDraftAsync(int draftListId, List<DraftCourseListMember> members, CancellationToken cancellationToken = default)
    {
        if (members == null || members.Count == 0) return;
        var existingIds = await _db.DraftCourseListMember
            .Where(m => m.DraftCourseListId == draftListId)
            .Select(m => m.EmployeeId)
            .ToHashSetAsync(cancellationToken);
        foreach (var m in members)
        {
            if (existingIds.Contains(m.EmployeeId)) continue;
            m.DraftCourseListId = draftListId;
            _db.DraftCourseListMember.Add(m);
            existingIds.Add(m.EmployeeId);
        }
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteDraftAsync(int draftListId, CancellationToken cancellationToken = default)
    {
        var list = await _db.DraftCourseList.FindAsync(new object[] { draftListId }, cancellationToken);
        if (list == null)
            throw new InvalidOperationException("Draft not found.");
        _db.DraftCourseList.Remove(list);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<DraftCourseListDto>> GetDraftCourseListsAsync(CancellationToken cancellationToken = default)
        => await GetListsByStatusAsync(DraftCourseStatus.Draft, cancellationToken);

    public async Task<List<DraftCourseListDto>> GetPendingApprovalListsAsync(CancellationToken cancellationToken = default)
        => await GetListsByStatusAsync(DraftCourseStatus.PendingFinalApproval, cancellationToken);

    public async Task MoveDraftToPendingAsync(int draftListId, string updatedBy, CancellationToken cancellationToken = default)
    {
        var list = await _db.DraftCourseList.FindAsync(new object[] { draftListId }, cancellationToken);
        if (list == null)
            throw new InvalidOperationException("Draft list not found.");
        if (list.Status == DraftCourseStatus.PendingFinalApproval)
            throw new InvalidOperationException("This list is already pending final approval.");

        var memberCount = await _db.DraftCourseListMember
            .CountAsync(m => m.DraftCourseListId == draftListId, cancellationToken);
        if (memberCount == 0)
            throw new InvalidOperationException("Draft list has no members.");

        list.Status = DraftCourseStatus.PendingFinalApproval;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<List<DraftCourseListDto>> GetListsByStatusAsync(string status, CancellationToken cancellationToken)
    {
        var lists = await _db.DraftCourseList
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync(cancellationToken);

        var result = new List<DraftCourseListDto>();
        foreach (var l in lists)
        {
            var members = await _db.DraftCourseListMember
                .Where(x => x.DraftCourseListId == l.Id)
                .ToListAsync(cancellationToken);
            var courseName = await GetCourseNameAsync(l.CourseNameId, cancellationToken);
            result.Add(new DraftCourseListDto
            {
                Id = l.Id,
                ListNo = l.ListNo,
                ListDate = l.ListDate.ToString("yyyy-MM-dd"),
                CourseNameId = l.CourseNameId,
                CourseName = courseName,
                DateFrom = l.DateFrom?.ToString("yyyy-MM-dd"),
                DateTo = l.DateTo?.ToString("yyyy-MM-dd"),
                Members = members.Select(MapMember).ToList(),
                CreatedBy = l.CreatedBy,
                CreatedDate = l.CreatedDate.ToString("o")
            });
        }
        return result;
    }

    public async Task<DraftCourseListDto> GetDraftCourseListByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var list = await _db.DraftCourseList.FindAsync(new object[] { id }, cancellationToken);
        if (list == null) return null;

        var members = await _db.DraftCourseListMember
            .Where(x => x.DraftCourseListId == id)
            .ToListAsync(cancellationToken);
        var courseName = await GetCourseNameAsync(list.CourseNameId, cancellationToken);

        return new DraftCourseListDto
        {
            Id = list.Id,
            ListNo = list.ListNo,
            ListDate = list.ListDate.ToString("yyyy-MM-dd"),
            CourseNameId = list.CourseNameId,
            CourseName = courseName,
            DateFrom = list.DateFrom?.ToString("yyyy-MM-dd"),
            DateTo = list.DateTo?.ToString("yyyy-MM-dd"),
            Members = members.Select(MapMember).ToList(),
            CreatedBy = list.CreatedBy,
            CreatedDate = list.CreatedDate.ToString("o")
        };
    }

    public async Task<int> SendFromDraftToCourseAsync(int draftListId, string createdBy, string courseNo = null, int? courseType = null, int? courseName = null, int? trainingInstituteId = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, string result = null, string auth = null, string remarks = null, Dictionary<int, string> memberRemarks = null, CancellationToken cancellationToken = default)
    {
        var list = await _db.DraftCourseList.FindAsync(new object[] { draftListId }, cancellationToken);
        if (list == null)
            throw new InvalidOperationException("Draft list not found.");

        var members = await _db.DraftCourseListMember
            .Where(x => x.DraftCourseListId == draftListId)
            .ToListAsync(cancellationToken);

        if (members.Count == 0)
            throw new InvalidOperationException("Draft list has no members.");

        var courseNameId = courseName ?? list.CourseNameId;

        var courseNameCode = courseNameId.HasValue
            ? await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeId == courseNameId.Value && c.CodeType == "CourseName")
                .Select(c => new { c.ParentCodeId })
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        var courseTypeId = courseType ?? courseNameCode?.ParentCodeId;

        var effectiveDateFrom = dateFrom ?? list.DateFrom;
        var effectiveDateTo = dateTo ?? list.DateTo;

        // Pre-load (one query) the employees who already have an RftsTraining row for
        // this course, so the per-member duplicate check below is an in-memory lookup
        // instead of a query per member — keeps approval fast for large drafts (1000+).
        var draftEmployeeIds = members.Select(m => m.EmployeeId).Distinct().ToList();
        var existingCourseEmpIds = courseNameId.HasValue
            ? (await _db.RftsTraining
                .Where(x => x.CourseName == courseNameId.Value && draftEmployeeIds.Contains(x.EmployeeId))
                .Select(x => x.EmployeeId)
                .ToListAsync(cancellationToken)).ToHashSet()
            : new HashSet<int>();

        int created = 0;
        var now = DateTimeOffset.UtcNow;
        foreach (var m in members)
        {
            if (courseNameId.HasValue && existingCourseEmpIds.Contains(m.EmployeeId))
                continue;

            var courseNoVal = !string.IsNullOrWhiteSpace(courseNo) ? courseNo.Trim() : list.ListNo;
            var memberRemark = memberRemarks != null && memberRemarks.TryGetValue(m.EmployeeId, out var mr) ? mr : null;
            var effectiveRemarks = !string.IsNullOrWhiteSpace(memberRemark) ? memberRemark : (!string.IsNullOrWhiteSpace(remarks) ? remarks : null);
            var rftsTraining = new RftsTraining
            {
                EmployeeId = m.EmployeeId,
                CourseType = courseTypeId,
                CourseName = courseNameId,
                CourseNo = courseNoVal,
                TrainingInstitueName = trainingInstituteId,
                DateFrom = effectiveDateFrom,
                DateTo = effectiveDateTo,
                Result = !string.IsNullOrWhiteSpace(result) ? result : null,
                Auth = !string.IsNullOrWhiteSpace(auth) ? auth : null,
                Remarks = effectiveRemarks,
                CreatedBy = createdBy ?? "System",
                CreatedDate = now,
                LastUpdatedBy = createdBy ?? "System",
                Lastupdate = now
            };
            _db.RftsTraining.Add(rftsTraining);
            created++;
        }

        // Mark every approved member as RFTS-completed so they drop off the
        // "Members pending RFTS" picker on /emp-send-to-course. Done in the same
        // SaveChanges as the RftsTraining inserts and draft removal so the whole
        // approval is atomic.
        if (draftEmployeeIds.Count > 0)
        {
            var employees = await _db.EmployeeInfo
                .Where(e => draftEmployeeIds.Contains(e.EmployeeID))
                .ToListAsync(cancellationToken);
            foreach (var emp in employees)
            {
                emp.IsRFTSComplted = RftsStatus.Yes;
                emp.LastUpdatedBy = createdBy ?? "System";
                emp.Lastupdate = now;
            }
        }

        _db.DraftCourseListMember.RemoveRange(members);
        _db.DraftCourseList.Remove(list);
        await _db.SaveChangesAsync(cancellationToken);
        return created;
    }

    public async Task<List<RftsTrainingDto>> GetAllRftsTrainingAsync(CancellationToken cancellationToken = default)
    {
        var records = await _db.RftsTraining
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync(cancellationToken);

        if (records.Count == 0) return new List<RftsTrainingDto>();

        var employeeIds = records.Select(r => r.EmployeeId).Distinct().ToList();
        var employees = await _db.VwEmployeeSearchInfo
            .AsNoTracking()
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);
        var empMap = employees.ToDictionary(e => e.EmployeeID);

        var courseNameIds = records.Where(r => r.CourseName.HasValue).Select(r => r.CourseName.Value).Distinct().ToList();
        var courseTypeIds = records.Where(r => r.CourseType.HasValue).Select(r => r.CourseType.Value).Distinct().ToList();
        var allCodeIds = courseNameIds.Union(courseTypeIds).Distinct().ToList();
        var codes = allCodeIds.Count > 0
            ? await _db.CommonCode.AsNoTracking()
                .Where(c => allCodeIds.Contains(c.CodeId))
                .Select(c => new { c.CodeId, c.CodeType, Name = c.CodeValueEN ?? c.DisplayCodeValueEN })
                .ToListAsync(cancellationToken)
            : new();
        var courseNameMap = codes.Where(c => c.CodeType == "CourseName").ToDictionary(c => c.CodeId, c => c.Name);
        var courseTypeMap = codes.Where(c => c.CodeType == "CourseType").ToDictionary(c => c.CodeId, c => c.Name);

        return records.Select(r =>
        {
            empMap.TryGetValue(r.EmployeeId, out var emp);
            return new RftsTrainingDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                FullNameEN = emp?.FullNameEN,
                RabId = emp?.RABID,
                ServiceId = emp?.ServiceId,
                RankName = emp?.Rank,
                CorpsName = emp?.Corps,
                TradeName = emp?.Trade,
                MotherUnitName = emp?.MotherOrganization,
                CourseTypeName = r.CourseType.HasValue && courseTypeMap.TryGetValue(r.CourseType.Value, out var ct) ? ct : null,
                CourseNameDisplay = r.CourseName.HasValue && courseNameMap.TryGetValue(r.CourseName.Value, out var cn) ? cn : null,
                CourseNo = r.CourseNo,
                DateFrom = r.DateFrom?.ToString("yyyy-MM-dd"),
                DateTo = r.DateTo?.ToString("yyyy-MM-dd"),
                Result = r.Result,
                Auth = r.Auth,
                Remarks = r.Remarks,
                CreatedBy = r.CreatedBy,
                CreatedDate = r.CreatedDate.ToString("o")
            };
        }).ToList();
    }

    public async Task<List<RftsCourseSummaryDto>> GetRftsCourseSummariesAsync(CancellationToken cancellationToken = default)
    {
        // One aggregated row per CourseNo — no employee join. All rows in a course
        // group share the same Type/Name/dates, so Max() picks the representative value.
        var groups = await _db.RftsTraining
            .AsNoTracking()
            .GroupBy(r => r.CourseNo)
            .Select(g => new
            {
                CourseNo = g.Key,
                MemberCount = g.Count(),
                CourseType = g.Max(x => x.CourseType),
                CourseName = g.Max(x => x.CourseName),
                DateFrom = g.Max(x => x.DateFrom),
                DateTo = g.Max(x => x.DateTo),
                LatestCreated = g.Max(x => x.CreatedDate)
            })
            .OrderByDescending(g => g.LatestCreated)
            .ToListAsync(cancellationToken);

        if (groups.Count == 0) return new List<RftsCourseSummaryDto>();

        var codeIds = groups.Where(g => g.CourseType.HasValue).Select(g => g.CourseType.Value)
            .Union(groups.Where(g => g.CourseName.HasValue).Select(g => g.CourseName.Value))
            .Distinct().ToList();
        var codes = codeIds.Count > 0
            ? await _db.CommonCode.AsNoTracking()
                .Where(c => codeIds.Contains(c.CodeId))
                .Select(c => new { c.CodeId, c.CodeType, Name = c.CodeValueEN ?? c.DisplayCodeValueEN })
                .ToListAsync(cancellationToken)
            : new();
        var courseNameMap = codes.Where(c => c.CodeType == "CourseName").ToDictionary(c => c.CodeId, c => c.Name);
        var courseTypeMap = codes.Where(c => c.CodeType == "CourseType").ToDictionary(c => c.CodeId, c => c.Name);

        return groups.Select(g => new RftsCourseSummaryDto
        {
            CourseNo = g.CourseNo,
            CourseTypeName = g.CourseType.HasValue && courseTypeMap.TryGetValue(g.CourseType.Value, out var ct) ? ct : null,
            CourseNameDisplay = g.CourseName.HasValue && courseNameMap.TryGetValue(g.CourseName.Value, out var cn) ? cn : null,
            DateFrom = g.DateFrom?.ToString("yyyy-MM-dd"),
            DateTo = g.DateTo?.ToString("yyyy-MM-dd"),
            MemberCount = g.MemberCount
        }).ToList();
    }

    public async Task<List<RftsTrainingDto>> GetRftsTrainingByCourseNoAsync(string courseNo, CancellationToken cancellationToken = default)
    {
        // Match the group's CourseNo exactly; treat null/empty as the same "no course no" bucket.
        var key = courseNo ?? string.Empty;
        var records = await _db.RftsTraining
            .AsNoTracking()
            .Where(r => (r.CourseNo ?? "") == key)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync(cancellationToken);

        if (records.Count == 0) return new List<RftsTrainingDto>();

        var employeeIds = records.Select(r => r.EmployeeId).Distinct().ToList();
        var employees = await _db.VwEmployeeSearchInfo
            .AsNoTracking()
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);
        var empMap = employees.ToDictionary(e => e.EmployeeID);

        var courseNameIds = records.Where(r => r.CourseName.HasValue).Select(r => r.CourseName.Value).Distinct().ToList();
        var courseTypeIds = records.Where(r => r.CourseType.HasValue).Select(r => r.CourseType.Value).Distinct().ToList();
        var allCodeIds = courseNameIds.Union(courseTypeIds).Distinct().ToList();
        var codes = allCodeIds.Count > 0
            ? await _db.CommonCode.AsNoTracking()
                .Where(c => allCodeIds.Contains(c.CodeId))
                .Select(c => new { c.CodeId, c.CodeType, Name = c.CodeValueEN ?? c.DisplayCodeValueEN })
                .ToListAsync(cancellationToken)
            : new();
        var courseNameMap = codes.Where(c => c.CodeType == "CourseName").ToDictionary(c => c.CodeId, c => c.Name);
        var courseTypeMap = codes.Where(c => c.CodeType == "CourseType").ToDictionary(c => c.CodeId, c => c.Name);

        return records.Select(r =>
        {
            empMap.TryGetValue(r.EmployeeId, out var emp);
            return new RftsTrainingDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                FullNameEN = emp?.FullNameEN,
                RabId = emp?.RABID,
                ServiceId = emp?.ServiceId,
                RankName = emp?.Rank,
                CorpsName = emp?.Corps,
                TradeName = emp?.Trade,
                MotherUnitName = emp?.MotherOrganization,
                CourseTypeName = r.CourseType.HasValue && courseTypeMap.TryGetValue(r.CourseType.Value, out var ct) ? ct : null,
                CourseNameDisplay = r.CourseName.HasValue && courseNameMap.TryGetValue(r.CourseName.Value, out var cn) ? cn : null,
                CourseNo = r.CourseNo,
                DateFrom = r.DateFrom?.ToString("yyyy-MM-dd"),
                DateTo = r.DateTo?.ToString("yyyy-MM-dd"),
                Result = r.Result,
                Auth = r.Auth,
                Remarks = r.Remarks,
                CreatedBy = r.CreatedBy,
                CreatedDate = r.CreatedDate.ToString("o")
            };
        }).ToList();
    }

    public async Task<List<RftsTrainingDto>> GetRftsTrainingByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var records = await _db.RftsTraining
            .AsNoTracking()
            .Where(r => r.EmployeeId == employeeId)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync(cancellationToken);

        return records.Select(r => new RftsTrainingDto
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            CourseNo = r.CourseNo,
            DateFrom = r.DateFrom?.ToString("yyyy-MM-dd"),
            DateTo = r.DateTo?.ToString("yyyy-MM-dd"),
            Remarks = r.Remarks
        }).ToList();
    }

    private async Task<string> GetCourseNameAsync(int? courseNameId, CancellationToken cancellationToken)
    {
        if (!courseNameId.HasValue) return null;
        var cc = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeId == courseNameId.Value && c.CodeType == "CourseName")
            .Select(c => c.CodeValueEN ?? c.DisplayCodeValueEN)
            .FirstOrDefaultAsync(cancellationToken);
        return cc ?? $"Course #{courseNameId}";
    }

    private static DraftCourseMemberDto MapMember(DraftCourseListMember m)
    {
        return new DraftCourseMemberDto
        {
            EmployeeId = m.EmployeeId,
            ServiceId = m.ServiceId,
            RabId = m.RabId,
            FullNameEN = m.FullNameEN,
            RankName = m.RankName,
            CorpsName = m.CorpsName,
            TradeName = m.TradeName,
            MotherUnitName = m.MotherUnitName
        };
    }
}
