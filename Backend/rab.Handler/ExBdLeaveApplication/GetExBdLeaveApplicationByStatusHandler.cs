using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Queries.ExBdLeaveApplication;
using Interfaces;

namespace Handler.ExBdLeaveApplication
{
    public class GetExBdLeaveApplicationByStatusHandler : IRequestHandler<GetExBdLeaveApplicationByStatus, IQueryable<rab.Models.ExBdLeaveApplication>>
    {
        private readonly IExBdLeaveApplication _repo;

        public GetExBdLeaveApplicationByStatusHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.ExBdLeaveApplication>> Handle(GetExBdLeaveApplicationByStatus request, CancellationToken cancellationToken)
        {
            List<rab.Models.ExBdLeaveApplication> list;

            if (!string.IsNullOrWhiteSpace(request.ApplicationStatus))
                list = (await _repo.FindByConditionAsync(x => x.ApplicationStatus == request.ApplicationStatus))
                    .OrderByDescending(x => x.ExBdLeaveApplicationId)
                    .ToList();
            else
                list = (await _repo.FindAllAsync())
                    .OrderByDescending(x => x.ExBdLeaveApplicationId)
                    .ToList();

            return list.AsQueryable();
        }
    }
}
