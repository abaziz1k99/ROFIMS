using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ExBdLeaveApplication;

namespace Handler.ExBdLeaveApplication
{
    public class GetExBdLeaveApplicationOnConditionHandler : IRequestHandler<GetExBdLeaveApplicationOnCondition, IQueryable<rab.Models.ExBdLeaveApplication>>
    {
        private readonly IExBdLeaveApplication _repo;
        public GetExBdLeaveApplicationOnConditionHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.ExBdLeaveApplication>> Handle(GetExBdLeaveApplicationOnCondition request, CancellationToken cancellationToken)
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
