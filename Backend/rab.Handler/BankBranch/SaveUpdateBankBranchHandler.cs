using MediatR;
using Interfaces;
using ViewModels;
using Commands.BankBranch;

namespace Handler.BankBranch
{
    public class SaveUpdateBankBranchHandler : IRequestHandler<SaveUpdateBankBranch, ResultViewModel>
    {
        private readonly IBankBranch ibankBranch;
        public SaveUpdateBankBranchHandler(IBankBranch _ibankBranch)
        {
            ibankBranch = _ibankBranch;
        }
        public async Task<ResultViewModel> Handle(SaveUpdateBankBranch request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await ibankBranch.SaveUpdateAsync(request.expression, request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
