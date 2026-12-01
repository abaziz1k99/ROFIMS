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
    public class GetPreviousRABServiceInfoOnConditionHandler : IRequestHandler<GetPreviousRABServiceInfoOnCondition, IQueryable<rab.Models.PreviousRABServiceInfo>>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public GetPreviousRABServiceInfoOnConditionHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.PreviousRABServiceInfo>> Handle(GetPreviousRABServiceInfoOnCondition request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.FindByConditionAsync(request.expression);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
