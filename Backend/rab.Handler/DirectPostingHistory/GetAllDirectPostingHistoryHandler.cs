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
    public class GetAllDirectPostingHistoryHandler : IRequestHandler<GetAllDirectPostingHistory, IQueryable<rab.Models.DirectPostingHistory>>
    {
        private readonly IDirectPostingHistory _repo;
        public GetAllDirectPostingHistoryHandler(IDirectPostingHistory repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.DirectPostingHistory>> Handle(GetAllDirectPostingHistory request, CancellationToken cancellationToken)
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
