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
    public class UpdatePreviousRABServiceInfoHandler : IRequestHandler<UpdatePreviousRABServiceInfo, ResultViewModel>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public UpdatePreviousRABServiceInfoHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(UpdatePreviousRABServiceInfo request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.UpdateAsync(request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
