using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Queries.BankBranch;
using rab.Models;

namespace Handler.BankBranch
{
    public class GetPaginatedBankBranchOnSearchHandler : IRequestHandler<GetPaginatedBankBranchOnSearch, List<rab.Models.BankBranch>>
    {
        private readonly IBankBranch _ibankBranch;

        public GetPaginatedBankBranchOnSearchHandler(IBankBranch ibankBranch)
        {
            _ibankBranch = ibankBranch;
        }

        public async Task<List<rab.Models.BankBranch>> Handle(GetPaginatedBankBranchOnSearch request, CancellationToken cancellationToken)
        {
            var expression = BuildSearchExpression(request.SearchValue, request.BankId);
            var data = await _ibankBranch.FindByConditionPaginated(expression, request.Paginated);
            return data;
        }

        private static Expression<Func<rab.Models.BankBranch, bool>> BuildSearchExpression(string searchValue, int? bankId)
        {
            Expression<Func<rab.Models.BankBranch, bool>> result = x => true;

            if (bankId.HasValue)
                result = x => x.BankId == bankId.Value;

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                var search = searchValue.Trim();
                if (bankId.HasValue)
                    result = x => x.BankId == bankId.Value &&
                        ((x.BranchNameEN != null && x.BranchNameEN.Contains(search)) ||
                         (x.BranchNameBN != null && x.BranchNameBN.Contains(search)) ||
                         (x.Location != null && x.Location.Contains(search)));
                else
                    result = x => (x.BranchNameEN != null && x.BranchNameEN.Contains(search)) ||
                                 (x.BranchNameBN != null && x.BranchNameBN.Contains(search)) ||
                                 (x.Location != null && x.Location.Contains(search));
            }

            return result;
        }
    }
}
