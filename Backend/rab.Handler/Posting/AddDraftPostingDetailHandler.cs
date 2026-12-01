using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class AddDraftPostingDetailHandler : IRequestHandler<AddDraftPostingDetailRequest, ResultViewModel>
{
    private const string EmployeeStatusDraftPosting      = "draftPosting";
    private const string EmployeeStatusDraftInterPosting = "draftInterPosting";

    private readonly Entity _db;

    public AddDraftPostingDetailHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(AddDraftPostingDetailRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "Select at least one employee." };

        var employeeIds = request.EmployeeIds.Distinct().ToList();
        var createdBy   = request.CreatedBy ?? "system";
        var now         = DateTimeOffset.UtcNow;

        if (request.IsInterPosting)
            return await HandleInterPosting(request.DraftPostingMasterId, employeeIds, createdBy, now, request.TransferRabUnitId, request.Remarks, cancellationToken);
        else
            return await HandleNewPosting(request.DraftPostingMasterId, employeeIds, createdBy, now, request.TransferRabUnitId, request.Remarks, cancellationToken);
    }

    private async Task<ResultViewModel> HandleNewPosting(
        int masterId, System.Collections.Generic.List<int> employeeIds,
        string createdBy, DateTimeOffset now, int? transferRabUnitId, string remarks, CancellationToken ct)
    {
        var masterExists = await _db.DraftPostingMaster.AnyAsync(m => m.Id == masterId, ct);
        if (!masterExists)
            return new ResultViewModel { StatusCode = 404, Description = "Draft posting list not found." };

        // Employees already in this list
        var alreadyInList = await _db.DraftPostingDetail
            .Where(d => d.DraftPostingMasterId == masterId && employeeIds.Contains(d.EmployeeId))
            .Select(d => d.EmployeeId)
            .ToListAsync(ct);

        var toAdd = employeeIds.Except(alreadyInList).ToList();
        if (toAdd.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "All selected employees are already in this posting list." };

        var sendingEmployees = await _db.EmployeeInfo.AsNoTracking()
            .Where(e => toAdd.Contains(e.EmployeeID)).ToDictionaryAsync(e => e.EmployeeID, ct);
        foreach (var empId in toAdd)
        {
            _db.DraftPostingDetail.Add(new DraftPostingDetail
            {
                DraftPostingMasterId     = masterId,
                EmployeeId               = empId,
                SendingRemark            = sendingEmployees.GetValueOrDefault(empId)?.SendingRemark,
                SendingRemarkType        = sendingEmployees.GetValueOrDefault(empId)?.SendingRemarkType,
                SendingRemarkCapturedAt  = now,
                TransferRabUnitId        = transferRabUnitId,
                Remarks                  = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim(),
                IsSendingNotesheetStatus = EmployeeStatusDraftPosting,
                CreatedBy                = createdBy,
                CreatedDate              = now
            });
        }

        // Update EmployeeInfo status
        var empInfos = await _db.EmployeeInfo
            .Where(e => toAdd.Contains(e.EmployeeID))
            .ToListAsync(ct);
        foreach (var emp in empInfos)
            emp.IsSendingNotesheetStatus = EmployeeStatusDraftPosting;

        await _db.SaveChangesAsync(ct);

        var skipped = alreadyInList.Count;
        var msg = skipped > 0
            ? $"{toAdd.Count} employee(s) added. {skipped} already in list (skipped)."
            : $"{toAdd.Count} employee(s) added successfully.";

        return new ResultViewModel { StatusCode = 200, Description = msg };
    }

    private async Task<ResultViewModel> HandleInterPosting(
        int masterId, System.Collections.Generic.List<int> employeeIds,
        string createdBy, DateTimeOffset now, int? transferRabUnitId, string remarks, CancellationToken ct)
    {
        var masterExists = await _db.DraftInterPostingMaster.AnyAsync(m => m.Id == masterId, ct);
        if (!masterExists)
            return new ResultViewModel { StatusCode = 404, Description = "Draft inter-posting list not found." };

        var alreadyInList = await _db.DraftInterPostingDetail
            .Where(d => d.DraftInterPostingMasterId == masterId && employeeIds.Contains(d.EmployeeId))
            .Select(d => d.EmployeeId)
            .ToListAsync(ct);

        var toAdd = employeeIds.Except(alreadyInList).ToList();
        if (toAdd.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "All selected employees are already in this posting list." };

        var sendingEmployees = await _db.EmployeeInfo.AsNoTracking()
            .Where(e => toAdd.Contains(e.EmployeeID)).ToDictionaryAsync(e => e.EmployeeID, ct);
        foreach (var empId in toAdd)
        {
            _db.DraftInterPostingDetail.Add(new DraftInterPostingDetail
            {
                DraftInterPostingMasterId = masterId,
                EmployeeId                = empId,
                InterPostingRemark        = sendingEmployees.GetValueOrDefault(empId)?.InterPostingRemark,
                InterPostingRemarkType    = sendingEmployees.GetValueOrDefault(empId)?.InterPostingRemarkType,
                InterPostingRemarkCapturedAt = now,
                TransferRabUnitId         = transferRabUnitId,
                Remarks                   = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim(),
                IsSendingNotesheetStatus  = EmployeeStatusDraftInterPosting,
                CreatedBy                 = createdBy,
                CreatedDate               = now
            });
        }

        var empInfos = await _db.EmployeeInfo
            .Where(e => toAdd.Contains(e.EmployeeID))
            .ToListAsync(ct);
        foreach (var emp in empInfos)
            emp.IsSendingNotesheetStatus = EmployeeStatusDraftInterPosting;

        await _db.SaveChangesAsync(ct);

        var skipped = alreadyInList.Count;
        var msg = skipped > 0
            ? $"{toAdd.Count} employee(s) added. {skipped} already in list (skipped)."
            : $"{toAdd.Count} employee(s) added successfully.";

        return new ResultViewModel { StatusCode = 200, Description = msg };
    }
}
