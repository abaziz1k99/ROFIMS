using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class CreateDraftNewPostingHandler : IRequestHandler<CreateDraftNewPostingRequest, ResultViewModel>
{
    private const string DraftPostingMasterStatusNew = "new";
    private const string EmployeeStatusDraftPosting = "draftPosting";

    private readonly Entity _db;

    public CreateDraftNewPostingHandler(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> Handle(CreateDraftNewPostingRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "Select at least one employee." };

        DateOnly draftDate;
        if (!DateOnly.TryParse(request.DraftPostingDate, out draftDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid draft posting date." };

        var employeeIds = request.EmployeeIds.Distinct().ToList();
        var employees = await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => employeeIds.Contains(v.EmployeeID))
            .ToListAsync(cancellationToken);

        if (employees.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "No valid employees found." };

        var createdBy = request.CreatedBy ?? "system";
        var employeeTypeIds = string.IsNullOrWhiteSpace(request.EmployeeTypeIds) ? null : request.EmployeeTypeIds.Trim();

        // The Draft Posting List No is generated on the SERVER (authoritative) — the value the
        // client sends is ignored. Officer and the other three member types (DAD/ORs/Civil) keep
        // SEPARATE per-year serials that each start at 001 and reset when the year rolls over.
        var officerIds = await DraftPostingNumberGenerator.LoadOfficerMemberTypeIdsAsync(_db, cancellationToken);
        var isOfficer = DraftPostingNumberGenerator.IsOfficer(employeeTypeIds, officerIds);
        var year = draftDate.Year;

        // EnableRetryOnFailure ⇒ a user-initiated transaction must run through the execution strategy
        // so it is retried as one unit. SERIALIZABLE isolation range-locks the master rows read while
        // computing the next serial, so two concurrent creates serialise and can never allocate the
        // same number; a resulting serialization/deadlock failure is transient and retried.
        var strategy = _db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            try
            {
                var existing = await _db.DraftPostingMaster
                    .AsNoTracking()
                    .Select(m => new { m.DraftPostingNo, m.EmployeeTypeIds })
                    .ToListAsync(cancellationToken);

                var draftPostingNo = DraftPostingNumberGenerator.Next(
                    isOfficer, year,
                    existing.Select(m => (m.DraftPostingNo, m.EmployeeTypeIds)),
                    officerIds);

                var now = DateTimeOffset.UtcNow;

                // Load EmployeeInfo for update in the same transaction
                var employeeInfos = await _db.EmployeeInfo
                    .Where(e => employeeIds.Contains(e.EmployeeID))
                    .ToListAsync(cancellationToken);
                foreach (var empInfo in employeeInfos)
                    empInfo.IsSendingNotesheetStatus = EmployeeStatusDraftPosting;

                var master = new DraftPostingMaster
                {
                    DraftPostingNo = draftPostingNo,
                    DraftPostingDate = draftDate,
                    DraftPostingStatus = DraftPostingMasterStatusNew,
                    EmployeeTypeIds = employeeTypeIds,
                    CreatedBy = createdBy,
                    CreatedDate = now
                };
                _db.DraftPostingMaster.Add(master);

                foreach (var emp in employees)
                {
                    _db.DraftPostingDetail.Add(new DraftPostingDetail
                    {
                        DraftPostingMaster = master,
                        EmployeeId = emp.EmployeeID,
                        SendingRemark = emp.SendingRemark,
                        SendingRemarkType = emp.SendingRemarkType,
                        SendingRemarkCapturedAt = now,
                        IsSendingNotesheetStatus = EmployeeStatusDraftPosting,
                        CreatedBy = createdBy,
                        CreatedDate = now
                    });
                }

                // Single insert/update: master + details + EmployeeInfo in one transaction
                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new ResultViewModel
                {
                    StatusCode = 200,
                    Description = $"Draft New Posting saved successfully. List No: {draftPostingNo}",
                    Data = draftPostingNo
                };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }
}
