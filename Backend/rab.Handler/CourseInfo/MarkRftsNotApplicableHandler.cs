using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.CourseInfo;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.CourseInfo;

public class MarkRftsNotApplicableHandler
    : IRequestHandler<MarkRftsNotApplicableRequest, ResultViewModel>
{
    private readonly Entity _db;

    public MarkRftsNotApplicableHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(MarkRftsNotApplicableRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.EmployeeId <= 0)
                return new ResultViewModel { StatusCode = 400, Description = "A member is required." };

            var remark = (request.Remark ?? string.Empty).Trim();
            if (remark.Length == 0)
                return new ResultViewModel { StatusCode = 400, Description = "A remark is required." };
            if (remark.Length > 500)
                remark = remark.Substring(0, 500);

            var emp = await _db.EmployeeInfo
                .FirstOrDefaultAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken);

            if (emp == null)
                return new ResultViewModel { StatusCode = 404, Description = "Member not found." };

            // Completing RFTS is a historical fact backed by an RftsTraining row —
            // it cannot be retroactively turned into "never had to do it".
            if (emp.IsRFTSComplted == RftsStatus.Yes)
            {
                return new ResultViewModel
                {
                    StatusCode = 409,
                    Description = "RFTS is already complete for this member — they cannot be marked Not Applicable."
                };
            }

            // Someone already booked onto a course would silently vanish from that
            // course's picker while still being a member of it.
            var onCourse = await _db.RftsCourseRefMember
                .AnyAsync(m => m.EmployeeId == request.EmployeeId, cancellationToken);
            if (onCourse)
            {
                return new ResultViewModel
                {
                    StatusCode = 409,
                    Description = "This member is already selected onto an RFTS course. Remove them from the course first."
                };
            }

            emp.IsRFTSComplted = RftsStatus.NotApplicable;
            emp.RftsRemark = remark;
            emp.LastUpdatedBy = string.IsNullOrWhiteSpace(request.CurrentUserId) ? "System" : request.CurrentUserId;
            emp.Lastupdate = DateTime.Now;

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel
            {
                StatusCode = 200,
                Description = "Marked as Not Applicable.",
                Data = emp.EmployeeID
            };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
