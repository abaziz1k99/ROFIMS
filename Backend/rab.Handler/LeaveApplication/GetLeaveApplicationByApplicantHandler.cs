using MediatR;
using Queries.LeaveApplication;
using Interfaces;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationByApplicantHandler : IRequestHandler<GetLeaveApplicationByApplicant, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly ILeaveApplication _repo;

        public GetLeaveApplicationByApplicantHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetLeaveApplicationByApplicant request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.ApplicantEmployeeId == request.ApplicantEmployeeId);
        }
    }
}
