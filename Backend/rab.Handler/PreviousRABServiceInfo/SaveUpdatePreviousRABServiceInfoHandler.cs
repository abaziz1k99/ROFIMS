using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;
using Commands.PreviousRABServiceInfo;
using rab.Models;

namespace Handler.PreviousRABServiceInfo
{
    public class SaveUpdatePreviousRABServiceInfoHandler : IRequestHandler<SaveUpdatePreviousRABServiceInfo, ResultViewModel>
    {
        private readonly IPreviousRABServiceInfo _repo;
        private readonly Entity _db;
        public SaveUpdatePreviousRABServiceInfoHandler(IPreviousRABServiceInfo repo, Entity db)
        {
            _repo = repo;
            _db = db;
        }
        public async Task<ResultViewModel> Handle(SaveUpdatePreviousRABServiceInfo request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Model.IsCurrentlyActive)
                {
                    var others = (await _repo.FindByConditionAsync(x => x.EmployeeID == request.Model.EmployeeID && x.PreviousRABServiceID != request.Model.PreviousRABServiceID)).ToList();
                    foreach (var o in others)
                    {
                        // Close out the previously-active record: its open "To" date becomes the
                        // new record's "From" date (the new posting starts where the old one ended).
                        if (o.IsCurrentlyActive && request.Model.ServiceFrom.HasValue)
                        {
                            o.ServiceTo = request.Model.ServiceFrom;
                            o.ServiceToPrecision = request.Model.ServiceFromPrecision;
                        }
                        o.IsCurrentlyActive = false;
                        await _repo.UpdateAsync(o);
                    }

                    // The currently-active posting's appointment becomes the employee's
                    // current appointment in EmployeeInfo.
                    if (request.Model.Appointment.HasValue)
                    {
                        var emp = await _db.EmployeeInfo
                            .FirstOrDefaultAsync(e => e.EmployeeID == request.Model.EmployeeID, cancellationToken);
                        if (emp != null)
                        {
                            emp.Appointment = request.Model.Appointment;
                            await _db.SaveChangesAsync(cancellationToken);
                        }
                    }
                }
                var data = await _repo.SaveUpdateAsync(request.expression, request.Model);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
