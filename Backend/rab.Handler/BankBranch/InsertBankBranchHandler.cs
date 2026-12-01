using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.BankBranch;

namespace Handler.BankBranch
{
    public class InsertBankBranchHandler : IRequestHandler<InsertBankBranch, ResultViewModel>
    {
        private readonly IBankBranch ibankBranch;
        public InsertBankBranchHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<ResultViewModel> Handle(InsertBankBranch request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.SaveAsync(request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
