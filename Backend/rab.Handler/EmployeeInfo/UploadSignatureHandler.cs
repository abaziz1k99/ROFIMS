using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using ViewModels;
using Commands.EmployeeInfo;

namespace Handler.EmployeeInfo
{
    public class UploadSignatureHandler : IRequestHandler<UploadSignature, ResultViewModel>
    {
        private readonly IEmployeeInfo _employeeInfo;

        public UploadSignatureHandler(IEmployeeInfo employeeInfo)
        {
            _employeeInfo = employeeInfo;
        }

        public async Task<ResultViewModel> Handle(UploadSignature request, CancellationToken cancellationToken)
        {
            var query = await _employeeInfo.FindByConditionAsync(e => e.EmployeeID == request.EmployeeId);
            var emp = query.FirstOrDefault();
            if (emp == null)
                return new ResultViewModel { StatusCode = 404, Description = "Employee not found" };

            emp.Signature = request.Signature;
            return await _employeeInfo.UpdateAsync(emp);
        }
    }
}
