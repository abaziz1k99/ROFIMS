using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.RABUnitAOR;

namespace Handler.RABUnitAOR
{
    public class GetRABUnitAORByUpazilaHandler : IRequestHandler<GetRABUnitAORByUpazila, IQueryable<rab.Models.RABUnitAOR>>
    {
        private readonly IRABUnitAOR _repo;

        public GetRABUnitAORByUpazilaHandler(IRABUnitAOR repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.RABUnitAOR>> Handle(GetRABUnitAORByUpazila request, CancellationToken cancellationToken)
        {
            var all = await _repo.FindByConditionAsync(x => x.UpazilaIds != null && x.UpazilaIds != "");
            var list = all.ToList();
            var idStr = request.UpazilaId.ToString();
            var match = list.Where(x => IsIdInCsv(x.UpazilaIds!, idStr)).AsQueryable();
            return match;
        }

        private static bool IsIdInCsv(string csv, string id) => ("," + csv.Trim() + ",").Contains("," + id + ",");
    }
}
