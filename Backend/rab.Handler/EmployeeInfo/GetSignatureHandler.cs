using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.EmployeeInfo;

namespace Handler.EmployeeInfo
{
    public class GetSignatureHandler : IRequestHandler<GetSignature, byte[]>
    {
        private readonly IEmployeeInfo _employeeInfo;

        public GetSignatureHandler(IEmployeeInfo employeeInfo)
        {
            _employeeInfo = employeeInfo;
        }

        public async Task<byte[]> Handle(GetSignature request, CancellationToken cancellationToken)
        {
            var query = await _employeeInfo.FindByConditionAsync(e => e.EmployeeID == request.EmployeeId);
            var emp = query.FirstOrDefault();
            return emp?.Signature;
        }
    }
}
