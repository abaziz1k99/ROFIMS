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
    public class GetAllBankBranchHandler : IRequestHandler<GetAllBankBranch, IQueryable<rab.Models.BankBranch>>
    {
        private readonly IBankBranch ibankBranch;
        public GetAllBankBranchHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<IQueryable<rab.Models.BankBranch>> Handle(GetAllBankBranch request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.FindAllAsync();
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
