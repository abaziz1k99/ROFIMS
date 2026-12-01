using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.RABUnitAOR;

namespace Handler.RABUnitAOR
{
    public class GetRABUnitAORByRabUnitHandler : IRequestHandler<GetRABUnitAORByRabUnit, IQueryable<rab.Models.RABUnitAOR>>
    {
        private readonly IRABUnitAOR _repo;

        public GetRABUnitAORByRabUnitHandler(IRABUnitAOR repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.RABUnitAOR>> Handle(GetRABUnitAORByRabUnit request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.RABUnitId == request.RabUnitId && x.Status);
        }
    }
}
