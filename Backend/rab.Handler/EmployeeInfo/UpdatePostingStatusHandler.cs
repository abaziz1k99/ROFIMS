using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using ViewModels;
using Commands.EmployeeInfo;

namespace Handler.EmployeeInfo
{
    public class UpdatePostingStatusHandler : IRequestHandler<UpdatePostingStatus, ResultViewModel>
    {
        private readonly IEmployeeInfo _employeeInfo;

        public UpdatePostingStatusHandler(IEmployeeInfo employeeInfo)
        {
            _employeeInfo = employeeInfo;
        }

        public async Task<ResultViewModel> Handle(UpdatePostingStatus request, CancellationToken cancellationToken)
        {
            if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "EmployeeIds is required." };

            int updated = 0;
            foreach (var empId in request.EmployeeIds)
            {
                var query = await _employeeInfo.FindByConditionAsync(e => e.EmployeeID == empId);
                var emp = query.FirstOrDefault();
                if (emp != null)
                {
                    emp.PostingStatus = request.PostingStatus;
                    await _employeeInfo.UpdateAsync(emp);
                    updated++;
                }
            }

            return new ResultViewModel { StatusCode = 200, Description = $"PostingStatus updated for {updated} employee(s)." };
        }
    }
}
