using System.Linq.Expressions;
using MediatR;
using Queries.LeaveApplication;
using Interfaces;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationByStatusHandler : IRequestHandler<GetLeaveApplicationByStatus, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly ILeaveApplication _repo;

        public GetLeaveApplicationByStatusHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetLeaveApplicationByStatus request, CancellationToken cancellationToken)
        {
            if (request.LeaveApplicationStatusId.HasValue)
            {
                Expression<Func<rab.Models.LeaveApplication, bool>> expr = x => x.LeaveApplicationStatusId == request.LeaveApplicationStatusId.Value;
                return await _repo.FindByConditionAsync(expr);
            }
            return await _repo.FindAllAsync();
        }
    }
}
