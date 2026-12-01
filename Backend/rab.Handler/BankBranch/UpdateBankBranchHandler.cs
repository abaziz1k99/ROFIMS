using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.BankBranch;

namespace Handler.BankBranch
{
    public class UpdateBankBranchHandler : IRequestHandler<UpdateBankBranch, ResultViewModel>
    {
        private readonly IBankBranch ibankBranch;
        public UpdateBankBranchHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<ResultViewModel> Handle(UpdateBankBranch request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.UpdateAsync(request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
