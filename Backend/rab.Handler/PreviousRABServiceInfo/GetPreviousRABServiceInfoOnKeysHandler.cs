using rab.Models;
using System;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.PreviousRABServiceInfo;

namespace Handler.PreviousRABServiceInfo
{
    public class GetPreviousRABServiceInfoOnKeysHandler : IRequestHandler<GetPreviousRABServiceInfoOnKeys, IQueryable<rab.Models.PreviousRABServiceInfo>>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public GetPreviousRABServiceInfoOnKeysHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.PreviousRABServiceInfo>> Handle(GetPreviousRABServiceInfoOnKeys request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.FindByConditionAsync(x => x.EmployeeID == request.EmployeeID && x.PreviousRABServiceID == request.PreviousRABServiceID);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
