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
    public class SaveUpdateExBdLeaveApplicationHandler : IRequestHandler<SaveUpdateExBdLeaveApplication, ResultViewModel>
    {
        private readonly IExBdLeaveApplication _repo;
        public SaveUpdateExBdLeaveApplicationHandler(IExBdLeaveApplication repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(SaveUpdateExBdLeaveApplication request, CancellationToken cancellationToken)
        {
            try
            {
                var model = request.Model;
                model.TotalDays = (model.ToDate.DayNumber - model.FromDate.DayNumber) + 1;
                model.Lastupdate = DateTimeOffset.UtcNow;

                var data = await _repo.SaveUpdateAsync(request.expression, model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
