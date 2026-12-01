using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Queries.BankBranch;

namespace Handler.BankBranch
{
    public class GetAllPaginatedBankBranchHandler : IRequestHandler<GetAllPaginatedBankBranch, List<rab.Models.BankBranch>>
    {
        private readonly IBankBranch _ibankBranch;

        public GetAllPaginatedBankBranchHandler(IBankBranch ibankBranch)
        {
            _ibankBranch = ibankBranch;
        }

        public Task<List<rab.Models.BankBranch>> Handle(GetAllPaginatedBankBranch request, CancellationToken cancellationToken)
        {
            var data = _ibankBranch.FindAllPaginated(request.Paginated);
            return Task.FromResult(data);
        }
    }
}
