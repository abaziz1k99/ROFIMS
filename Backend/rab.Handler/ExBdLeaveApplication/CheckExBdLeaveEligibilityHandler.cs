using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ExBdLeaveApplication;
using rab.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace Handler.ExBdLeaveApplication
{
    public class CheckExBdLeaveEligibilityHandler : IRequestHandler<CheckExBdLeaveEligibility, ResultViewModel>
    {
        private readonly IEmployeeInfo _employeeRepo;
        private readonly Entity _db;

        public CheckExBdLeaveEligibilityHandler(IEmployeeInfo employeeRepo, Entity db)
        {
            _employeeRepo = employeeRepo;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(CheckExBdLeaveEligibility request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();

            // ── Rule 1: Employee must be presently serving ──
            // Skipped when editing (ExcludeApplicationId set): the application already exists,
            // so only its dates are re-validated.
            if (request.ExcludeApplicationId == null)
            {
                var employees = await _employeeRepo.FindByConditionAsync(
                    e => e.EmployeeID == request.EmployeeId);
                var employee = employees.FirstOrDefault();

                if (employee == null)
                {
                    result.StatusCode = 400;
                    result.Description = "Employee not found.";
                    return result;
                }

                if (employee.PostingStatus != PostingStatus.Servings)
                {
                    result.StatusCode = 400;
                    result.Description = $"Employee is not presently serving. Current status: {employee.PostingStatus ?? "Unknown"}.";
                    return result;
                }
            }

            // ── Rule 2: No date overlap (only when dates are provided) ──
            // A member may hold several applications at once (Received / Processing /
            // Approved) as long as their date ranges don't clash; Cleared ones and those
            // whose note sheet was declined/cancelled are ignored, so their dates are free
            // to re-apply. There is deliberately no "one active application" rule.
            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                var overlap = await FindOverlapMessageAsync(
                    _db, request.EmployeeId, request.FromDate.Value, request.ToDate.Value, request.ExcludeApplicationId);
                if (overlap != null)
                {
                    result.StatusCode = 400;
                    result.Description = overlap;
                    return result;
                }
            }

            // ── All checks passed ──
            result.StatusCode = 200;
            result.Description = "Employee is eligible for Ex-BD leave.";
            return result;
        }

        /// <summary>
        /// Error text for the first of the employee's blocking Ex-BD leave applications whose
        /// dates overlap [fromDate, toDate], or null when there is none. excludeApplicationId
        /// leaves out the application being edited. Shared with UpdateExBdLeaveApplicationHandler.
        /// Applications whose note sheet was declined/cancelled no longer hold their dates, so
        /// the employee may re-apply for the same date or date range.
        /// </summary>
        public static async Task<string> FindOverlapMessageAsync(
            Entity db, int employeeId, DateOnly fromDate, DateOnly toDate, int? excludeApplicationId)
        {
            var excludeId = excludeApplicationId ?? 0;

            var overlappingApps = await db.ExBdLeaveApplication
                .AsNoTracking()
                .Where(a => a.ApplicantEmployeeId == employeeId
                    && !a.IsDeleted
                    && a.ExBdLeaveApplicationId != excludeId
                    && a.ApplicationStatus != ExBdLeaveStatus.Cleared
                    && a.FromDate <= toDate
                    && a.ToDate >= fromDate
                    && !db.NoteSheetInfo.Any(n => n.ExBdLeaveApplicationId == a.ExBdLeaveApplicationId
                                               && n.CurrentStatus == NoteSheetCurrentStatus.Cancel))
                .ToListAsync();

            var overlap = overlappingApps.FirstOrDefault();
            return overlap == null
                ? null
                : $"The requested date range overlaps with an existing Ex-BD leave application (#{overlap.ExBdLeaveApplicationId}: {overlap.FromDate:dd-MMM-yyyy} to {overlap.ToDate:dd-MMM-yyyy}, Status: {overlap.ApplicationStatus}).";
        }
    }
}
