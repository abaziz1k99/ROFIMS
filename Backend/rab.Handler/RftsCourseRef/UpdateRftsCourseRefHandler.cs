using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.RftsCourseRef;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class UpdateRftsCourseRefHandler
    : IRequestHandler<UpdateRftsCourseRefRequest, ResultViewModel>
{
    private readonly Entity _db;

    public UpdateRftsCourseRefHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(UpdateRftsCourseRefRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _db.RftsCourseRef
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Course / Reference not found." };

            var courseRefNo = (request.CourseRefNo ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(courseRefNo))
                return new ResultViewModel { StatusCode = 400, Description = "Course No / Reference No is required." };

            if (request.CourseDate == null)
                return new ResultViewModel { StatusCode = 400, Description = "Date is required." };

            // Same uniqueness rule as create, ignoring the row being edited.
            var duplicate = await _db.RftsCourseRef
                .AnyAsync(x => !x.IsDeleted && x.Id != request.Id && x.CourseRefNo == courseRefNo, cancellationToken);

            if (duplicate)
                return new ResultViewModel { StatusCode = 409, Description = $"Course No / Reference No '{courseRefNo}' already exists." };

            entity.CourseRefNo = courseRefNo;
            entity.CourseDate = request.CourseDate.Value;
            entity.Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim();
            entity.Status = request.Status;
            entity.LastUpdatedBy = string.IsNullOrWhiteSpace(request.LastUpdatedBy) ? "system" : request.LastUpdatedBy;
            entity.Lastupdate = DateTimeOffset.Now;

            // Members == null means "header-only edit" — leave the selection as it is.
            // A non-null list (including an empty one) replaces the whole set.
            if (request.Members != null)
            {
                var existing = await _db.RftsCourseRefMember
                    .Where(x => x.RftsCourseRefId == entity.Id)
                    .ToListAsync(cancellationToken);

                var members = MemberMapper.Map(entity.Id, request.Members);
                var keptIds = members.Select(m => m.EmployeeId).ToHashSet();
                var droppedIds = existing.Where(x => !keptIds.Contains(x.EmployeeId))
                                         .Select(x => x.EmployeeId)
                                         .ToList();

                // Dropping a member here is the same act as removing them on the
                // list page, so it obeys the same rule: RFTS-complete members stay.
                var blocked = await RemoveRftsCourseRefMembersHandler
                    .RftsCompletedNamesAsync(_db, droppedIds, cancellationToken);

                if (blocked.Count > 0)
                {
                    return new ResultViewModel
                    {
                        StatusCode = 409,
                        Description = $"Cannot remove {RemoveRftsCourseRefMembersHandler.Describe(blocked)} from this course — RFTS is already complete for {(blocked.Count == 1 ? "this member" : "these members")}."
                    };
                }

                _db.RftsCourseRefMember.RemoveRange(existing);
                if (members.Count > 0)
                    _db.RftsCourseRefMember.AddRange(members);
            }

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Updated successfully", Data = entity.Id };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
