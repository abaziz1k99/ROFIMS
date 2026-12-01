using MediatR;
using Queries.LeaveApplication;
using Interfaces;

namespace Handler.LeaveApplication
{
    public class GetAllLeaveApplicationHandler : IRequestHandler<GetAllLeaveApplication, IQueryable<rab.Models.LeaveApplication>>
    {
        private readonly ILeaveApplication _repo;

        public GetAllLeaveApplicationHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.LeaveApplication>> Handle(GetAllLeaveApplication request, CancellationToken cancellationToken)
        {
            return await _repo.FindAllAsync();
        }
    }
}
