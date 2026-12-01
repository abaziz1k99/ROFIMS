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
    public class GetAllExBdLeaveApplicationHandler : IRequestHandler<GetAllExBdLeaveApplication, IQueryable<rab.Models.ExBdLeaveApplication>>
    {
        private readonly IExBdLeaveApplication _repo;
        public GetAllExBdLeaveApplicationHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }
        public async Task<IQueryable<rab.Models.ExBdLeaveApplication>> Handle(GetAllExBdLeaveApplication request, CancellationToken cancellationToken)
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
