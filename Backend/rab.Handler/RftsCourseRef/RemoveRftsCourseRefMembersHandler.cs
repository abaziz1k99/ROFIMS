using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.RftsCourseRef;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class RemoveRftsCourseRefMembersHandler
    : IRequestHandler<RemoveRftsCourseRefMembersRequest, ResultViewModel>
{
    private readonly Entity _db;

    public RemoveRftsCourseRefMembersHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(RemoveRftsCourseRefMembersRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one member is required." };

            var ids = request.EmployeeIds.Distinct().ToList();

            var members = await _db.RftsCourseRefMember
                .Where(x => x.RftsCourseRefId == request.RftsCourseRefId && ids.Contains(x.EmployeeId))
                .ToListAsync(cancellationToken);

            if (members.Count == 0)
                return new ResultViewModel { StatusCode = 404, Description = "No matching members found on this course." };

            // A member who has completed RFTS is a historical record — removing them
            // would erase the trail of which course they completed it on.
            var completed = await RftsCompletedNamesAsync(_db, members.Select(m => m.EmployeeId).ToList(), cancellationToken);

            if (completed.Count > 0)
            {
                return new ResultViewModel
                {
                    StatusCode = 409,
                    Description = $"Cannot remove {Describe(completed)} — RFTS is already complete for {(completed.Count == 1 ? "this member" : "these members")}."
                };
            }

            _db.RftsCourseRefMember.RemoveRange(members);
            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Removed successfully", Data = members.Count };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }

    /// <summary>Display names of the given employees whose RFTS is already complete.</summary>
    internal static async Task<List<string>> RftsCompletedNamesAsync(
        Entity db, List<int> employeeIds, CancellationToken cancellationToken)
    {
        if (employeeIds == null || employeeIds.Count == 0)
            return new List<string>();

        return await db.EmployeeInfo
            .AsNoTracking()
            .Where(e => employeeIds.Contains(e.EmployeeID) && e.IsRFTSComplted == RftsStatus.Yes)
            .Select(e => e.FullNameEN ?? e.ServiceId ?? ("Employee #" + e.EmployeeID))
            .ToListAsync(cancellationToken);
    }

    /// <summary>"A, B and 3 more" — keeps the message readable for bulk removals.</summary>
    internal static string Describe(List<string> names)
    {
        if (names.Count <= 3) return string.Join(", ", names);
        return string.Join(", ", names.Take(3)) + $" and {names.Count - 3} more";
    }
}
