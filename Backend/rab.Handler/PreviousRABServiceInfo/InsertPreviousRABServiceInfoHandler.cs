using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PreviousRABServiceInfo;

namespace Handler.PreviousRABServiceInfo
{
    public class InsertPreviousRABServiceInfoHandler : IRequestHandler<InsertPreviousRABServiceInfo, ResultViewModel>
    {
        private readonly IPreviousRABServiceInfo _repo;
        public InsertPreviousRABServiceInfoHandler(IPreviousRABServiceInfo repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(InsertPreviousRABServiceInfo request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Model.IsCurrentlyActive)
                {
                    var others = (await _repo.FindByConditionAsync(x => x.EmployeeID == request.Model.EmployeeID)).ToList();
                    foreach (var o in others)
                    {
                        o.IsCurrentlyActive = false;
                        await _repo.UpdateAsync(o);
                    }
                }
                var data = await _repo.SaveAsync(request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
