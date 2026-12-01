using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.RftsCourseRef;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class DeleteRftsCourseRefHandler
    : IRequestHandler<DeleteRftsCourseRefRequest, ResultViewModel>
{
    private readonly Entity _db;

    public DeleteRftsCourseRefHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(DeleteRftsCourseRefRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _db.RftsCourseRef
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Course / Reference not found." };

            // A course must be emptied before it can be deleted, so members are
            // never removed as an invisible side effect of deleting the header.
            var memberCount = await _db.RftsCourseRefMember
                .CountAsync(x => x.RftsCourseRefId == entity.Id, cancellationToken);

            if (memberCount > 0)
            {
                return new ResultViewModel
                {
                    StatusCode = 409,
                    Description = $"This course still has {memberCount} member(s). Remove all members before deleting the course."
                };
            }

            entity.IsDeleted = true;
            entity.LastUpdatedBy = string.IsNullOrWhiteSpace(request.LastUpdatedBy) ? "system" : request.LastUpdatedBy;
            entity.Lastupdate = DateTimeOffset.Now;

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Deleted successfully" };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
