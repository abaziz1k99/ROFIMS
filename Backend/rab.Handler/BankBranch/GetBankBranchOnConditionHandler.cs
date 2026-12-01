using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.BankBranch;

namespace Handler.BankBranch
{
    public class GetBankBranchOnConditionHandler : IRequestHandler<GetBankBranchOnCondition, IQueryable<rab.Models.BankBranch>>
    {
        private readonly IBankBranch ibankBranch;
        public GetBankBranchOnConditionHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<IQueryable<rab.Models.BankBranch>> Handle(GetBankBranchOnCondition request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.FindByConditionAsync(request.expression);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
