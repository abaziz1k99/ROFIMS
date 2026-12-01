using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using Queries.DirectPostingHistory;

namespace Handler.DirectPostingHistory
{
    public class GetDirectPostingHistoryOnConditionHandler : IRequestHandler<GetDirectPostingHistoryOnCondition, IQueryable<rab.Models.DirectPostingHistory>>
    {
        private readonly IDirectPostingHistory _repo;
        public GetDirectPostingHistoryOnConditionHandler(IDirectPostingHistory repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.DirectPostingHistory>> Handle(GetDirectPostingHistoryOnCondition request, CancellationToken cancellationToken)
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
