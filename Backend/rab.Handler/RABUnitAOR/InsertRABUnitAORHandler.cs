using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RABUnitAOR;

namespace Handler.RABUnitAOR
{
    public class InsertRABUnitAORHandler : IRequestHandler<InsertRABUnitAOR, ResultViewModel>
    {
        private readonly IRABUnitAOR _repo;

        public InsertRABUnitAORHandler(IRABUnitAOR repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(InsertRABUnitAOR request, CancellationToken cancellationToken)
        {
            try
            {
                var model = request.Model;

                // Replace existing rows for this RAB Unit with the new single record (one AOR config per RAB Unit)
                Expression<Func<rab.Models.RABUnitAOR, bool>> expr = x => x.RABUnitId == model.RABUnitId;
                await _repo.DeleteAsync(expr);

                return await _repo.SaveAsync(model);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
