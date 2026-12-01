using System.Linq.Expressions;
using MediatR;
using Queries.LeaveApplication;
using Interfaces;

namespace Handler.LeaveApplication
{
    public class GetLeaveApplicationByStatusForUserHandler : IRequestHandler<GetLeaveApplicationByStatusForUser, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly ILeaveApplication _repo;

        public GetLeaveApplicationByStatusForUserHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetLeaveApplicationByStatusForUser request, CancellationToken cancellationToken)
        {
            var empId = request.CurrentUserEmployeeId;
            var statusId = request.LeaveApplicationStatusId;

            // Only applicant, appliedBy, or finalApprover can see the application
            Expression<Func<rab.Models.LeaveApplication, bool>> expr = x =>
                (x.ApplicantEmployeeId == empId || x.AppliedByEmployeeId == empId || (x.FinalApproverId != null && x.FinalApproverId == empId))
                && (!statusId.HasValue || x.LeaveApplicationStatusId == statusId.Value);

            return await _repo.FindByConditionAsync(expr);
        }
    }
}
