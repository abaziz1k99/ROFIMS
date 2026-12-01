using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.BankBranch;

namespace Handler.BankBranch
{
    public class GetBankBranchOnKeysHandler : IRequestHandler<GetBankBranchOnKeys, IQueryable<rab.Models.BankBranch>>
    {
        private readonly IBankBranch ibankBranch;
        public GetBankBranchOnKeysHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<IQueryable<rab.Models.BankBranch>> Handle(GetBankBranchOnKeys request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.FindByConditionAsync(x => x.BankBranchId == request.BankBranchId);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
