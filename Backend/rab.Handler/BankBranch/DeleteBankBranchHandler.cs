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
    public class DeleteBankBranchHandler : IRequestHandler<DeleteBankBranch, ResultViewModel>
    {
        private readonly IBankBranch ibankBranch;
        public DeleteBankBranchHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<ResultViewModel> Handle(DeleteBankBranch request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.DeleteAsync(x => x.BankBranchId == request.BankBranchId);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
