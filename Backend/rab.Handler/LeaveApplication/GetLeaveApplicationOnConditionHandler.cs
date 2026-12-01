using MediatR;
using Queries.LeaveApplication;
using Interfaces;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationOnConditionHandler : IRequestHandler<GetLeaveApplicationOnCondition, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly ILeaveApplication _repo;

        public GetLeaveApplicationOnConditionHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetLeaveApplicationOnCondition request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(request.Expression);
        }
    }
}
