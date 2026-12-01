using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ExBdLeaveApplication;
using rab.Model.Enums;

namespace Handler.ExBdLeaveApplication
{
    public class InsertExBdLeaveApplicationHandler : IRequestHandler<InsertExBdLeaveApplication, ResultViewModel>
    {
        private readonly IExBdLeaveApplication _repo;
        public InsertExBdLeaveApplicationHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(InsertExBdLeaveApplication request, CancellationToken cancellationToken)
        {
            try
            {
                var model = request.Model;
                model.ExBdLeaveApplicationId = 0;
                model.ApplicationStatus = ExBdLeaveStatus.Received;
                model.TotalDays = (model.ToDate.DayNumber - model.FromDate.DayNumber) + 1;
                model.CreatedDate = DateTimeOffset.UtcNow;
                model.Lastupdate = DateTimeOffset.UtcNow;

                return await _repo.SaveAsync(model);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
