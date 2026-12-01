using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PreviousRABServiceInfo;

namespace Handler.PreviousRABServiceInfo
{
    public class DeletePreviousRABServiceInfoHandler : IRequestHandler<DeletePreviousRABServiceInfo, ResultViewModel>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public DeletePreviousRABServiceInfoHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(DeletePreviousRABServiceInfo request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.DeleteAsync(x => x.EmployeeID == request.EmployeeID && x.PreviousRABServiceID == request.PreviousRABServiceID);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
