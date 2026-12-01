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

public class CreateRftsCourseRefHandler
    : IRequestHandler<CreateRftsCourseRefRequest, ResultViewModel>
{
    private readonly Entity _db;

    public CreateRftsCourseRefHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(CreateRftsCourseRefRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var courseRefNo = (request.CourseRefNo ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(courseRefNo))
                return new ResultViewModel { StatusCode = 400, Description = "Course No / Reference No is required." };

            if (request.CourseDate == null)
                return new ResultViewModel { StatusCode = 400, Description = "Date is required." };

            // Course No / Reference No identifies the course on the RFTS screens,
            // so it has to stay unique among the rows that are still live.
            var duplicate = await _db.RftsCourseRef
                .AnyAsync(x => !x.IsDeleted && x.CourseRefNo == courseRefNo, cancellationToken);

            if (duplicate)
                return new ResultViewModel { StatusCode = 409, Description = $"Course No / Reference No '{courseRefNo}' already exists." };

            var entity = new rab.Models.RftsCourseRef
            {
                CourseRefNo = courseRefNo,
                CourseDate = request.CourseDate.Value,
                Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim(),
                Status = request.Status,
                IsDeleted = false,
                CreatedBy = string.IsNullOrWhiteSpace(request.CreatedBy) ? "system" : request.CreatedBy,
                CreatedDate = DateTimeOffset.Now
            };

            _db.RftsCourseRef.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);

            var members = MemberMapper.Map(entity.Id, request.Members);
            if (members.Count > 0)
            {
                _db.RftsCourseRefMember.AddRange(members);
                await _db.SaveChangesAsync(cancellationToken);
            }

            return new ResultViewModel
            {
                StatusCode = 200,
                Description = "Saved successfully",
                Data = new { Id = entity.Id, MemberCount = members.Count }
            };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
