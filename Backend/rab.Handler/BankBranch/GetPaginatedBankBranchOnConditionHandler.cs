using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Queries.BankBranch;

namespace Handler.BankBranch
{
    public class GetPaginatedBankBranchOnConditionHandler : IRequestHandler<GetPaginatedBankBranchOnCondition, List<rab.Models.BankBranch>>
    {
        private readonly IBankBranch _ibankBranch;

        public GetPaginatedBankBranchOnConditionHandler(IBankBranch ibankBranch)
        {
            _ibankBranch = ibankBranch;
        }

        public async Task<List<rab.Models.BankBranch>> Handle(GetPaginatedBankBranchOnCondition request, CancellationToken cancellationToken)
        {
            var data = await _ibankBranch.FindByConditionPaginated(request.Expression, request.Paginated);
            return data;
        }
    }
}
