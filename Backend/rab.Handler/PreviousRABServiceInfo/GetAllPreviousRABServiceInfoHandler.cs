using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PreviousRABServiceInfo;

namespace Handler.PreviousRABServiceInfo
{
    public class GetAllPreviousRABServiceInfoHandler : IRequestHandler<GetAllPreviousRABServiceInfo, IQueryable<rab.Models.PreviousRABServiceInfo>>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public GetAllPreviousRABServiceInfoHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.PreviousRABServiceInfo>> Handle(GetAllPreviousRABServiceInfo request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.FindAllAsync();
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
