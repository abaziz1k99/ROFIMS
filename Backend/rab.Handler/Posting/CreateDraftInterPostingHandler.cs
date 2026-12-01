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

public class CreateDraftInterPostingHandler : IRequestHandler<CreateDraftInterPostingRequest, ResultViewModel>
{
    private const string DraftInterPostingMasterStatusNew = "new";
    private const string EmployeeStatusDraftInterPosting = "draftInterPosting";

    private readonly Entity _db;

    public CreateDraftInterPostingHandler(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> Handle(CreateDraftInterPostingRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "Select at least one employee." };

        DateOnly draftDate;
        if (!DateOnly.TryParse(request.DraftInterPostingDate, out draftDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid draft inter posting date." };

        var employeeIds = request.EmployeeIds.Distinct().ToList();
        var employees = await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => employeeIds.Contains(v.EmployeeID))
            .ToListAsync(cancellationToken);

        if (employees.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "No valid employees found." };

        var createdBy = request.CreatedBy ?? "system";
        var employeeTypeIds = string.IsNullOrWhiteSpace(request.EmployeeTypeIds) ? null : request.EmployeeTypeIds.Trim();

        // The Draft Inter Posting List No is generated on the SERVER (authoritative) — the value the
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
                var existing = await _db.DraftInterPostingMaster
                    .AsNoTracking()
                    .Select(m => new { m.DraftInterPostingNo, m.EmployeeTypeIds })
                    .ToListAsync(cancellationToken);

                var draftInterPostingNo = DraftPostingNumberGenerator.Next(
                    isOfficer, year,
                    existing.Select(m => (m.DraftInterPostingNo, m.EmployeeTypeIds)),
                    officerIds);

                var now = DateTimeOffset.UtcNow;

                // IsSendingNotesheetStatus is already set in Step 1 (from Presently Serving Members).
                // No need to update EmployeeInfo here.

                var master = new DraftInterPostingMaster
                {
                    DraftInterPostingNo = draftInterPostingNo,
                    DraftInterPostingDate = draftDate,
                    DraftInterPostingStatus = DraftInterPostingMasterStatusNew,
                    EmployeeTypeIds = employeeTypeIds,
                    CreatedBy = createdBy,
                    CreatedDate = now
                };
                _db.DraftInterPostingMaster.Add(master);

                foreach (var emp in employees)
                {
                    _db.DraftInterPostingDetail.Add(new DraftInterPostingDetail
                    {
                        DraftInterPostingMaster = master,
                        EmployeeId = emp.EmployeeID,
                        // Freeze the sending pair separately from the editable draft Remarks.
                        InterPostingRemark = emp.InterPostingRemark,
                        InterPostingRemarkType = emp.InterPostingRemarkType,
                        InterPostingRemarkCapturedAt = now,
                        Remarks = null,
                        IsSendingNotesheetStatus = EmployeeStatusDraftInterPosting,
                        CreatedBy = createdBy,
                        CreatedDate = now
                    });
                }

                // Single insert/update: master + details in one transaction
                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new ResultViewModel
                {
                    StatusCode = 200,
                    Description = $"Draft Inter Posting saved successfully. List No: {draftInterPostingNo}",
                    Data = draftInterPostingNo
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
