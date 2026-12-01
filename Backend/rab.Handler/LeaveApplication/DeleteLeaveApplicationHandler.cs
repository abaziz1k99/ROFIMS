using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Commands.LeaveApplication;

namespace Handler.LeaveApplication
{
    public class DeleteLeaveApplicationHandler : IRequestHandler<DeleteLeaveApplication, ResultViewModel>
    {
        private readonly ILeaveApplication _repo;

        public DeleteLeaveApplicationHandler(ILeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteLeaveApplication request, CancellationToken cancellationToken)
        {
            var list = await _repo.FindByConditionAsync(x => x.LeaveApplicationId == request.LeaveApplicationId);
            var existing = list.FirstOrDefault();
            if (existing == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            if (existing.LeaveApplicationStatusId != 1)
                return new ResultViewModel { StatusCode = 400, Description = "Only draft applications can be deleted." };

            return await _repo.DeleteAsync(x => x.LeaveApplicationId == request.LeaveApplicationId);
        }
    }
}
