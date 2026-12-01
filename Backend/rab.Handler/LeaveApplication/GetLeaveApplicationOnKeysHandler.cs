using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.LeaveApplication;
using rab.Models;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationOnKeysHandler : IRequestHandler<GetLeaveApplicationOnKeys, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly Entity _db;

        public GetLeaveApplicationOnKeysHandler(Entity db)
        {
            _db = db;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetLeaveApplicationOnKeys request, CancellationToken cancellationToken)
        {
            var list = await _db.LeaveApplication.AsNoTracking()
                .Include(x => x.LeaveDetails)
                .Include(x => x.Recommenders)
                .Include(x => x.Attachments).ThenInclude(a => a.File)
                .Include(x => x.ReturnHistory)
                .Where(x => x.LeaveApplicationId == request.LeaveApplicationId)
                .ToListAsync(cancellationToken);
            return list.AsQueryable();
        }
    }
}
