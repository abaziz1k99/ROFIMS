using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ExBdLeaveApplication;

namespace Handler.ExBdLeaveApplication
{
    public class DeleteExBdLeaveApplicationHandler : IRequestHandler<DeleteExBdLeaveApplication, ResultViewModel>
    {
        private readonly IExBdLeaveApplication _repo;
        public DeleteExBdLeaveApplicationHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(DeleteExBdLeaveApplication request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.DeleteAsync(x => x.ExBdLeaveApplicationId == request.ExBdLeaveApplicationId);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
