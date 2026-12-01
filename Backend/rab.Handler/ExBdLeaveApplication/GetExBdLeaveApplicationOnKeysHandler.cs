using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ExBdLeaveApplication;

namespace Handler.ExBdLeaveApplication
{
    public class GetExBdLeaveApplicationOnKeysHandler : IRequestHandler<GetExBdLeaveApplicationOnKeys, IQueryable<rab.Models.ExBdLeaveApplication>>
    {
        private readonly IExBdLeaveApplication _repo;
        public GetExBdLeaveApplicationOnKeysHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.ExBdLeaveApplication>> Handle(GetExBdLeaveApplicationOnKeys request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.FindByConditionAsync(x => x.ExBdLeaveApplicationId == request.ExBdLeaveApplicationId);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
