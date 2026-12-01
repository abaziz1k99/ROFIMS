using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ExBdLeaveApplication;

namespace Handler.ExBdLeaveApplication
{
    public class UpdateExBdLeaveApplicationHandler : IRequestHandler<UpdateExBdLeaveApplication, ResultViewModel>
    {
        private readonly IExBdLeaveApplication _repo;
        private readonly Entity _db;
        public UpdateExBdLeaveApplicationHandler(IExBdLeaveApplication repo, Entity db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(UpdateExBdLeaveApplication request, CancellationToken cancellationToken)
        {
            try
            {
                var model = request.Model;

                // Edited dates must not clash with the member's other applications (this one excluded).
                var overlap = await CheckExBdLeaveEligibilityHandler.FindOverlapMessageAsync(
                    _db, model.ApplicantEmployeeId, model.FromDate, model.ToDate, model.ExBdLeaveApplicationId);
                if (overlap != null)
                    return new ResultViewModel { StatusCode = 400, Description = overlap };

                model.TotalDays = (model.ToDate.DayNumber - model.FromDate.DayNumber) + 1;
                model.Lastupdate = DateTimeOffset.UtcNow;

                return await _repo.UpdateAsync(model);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
