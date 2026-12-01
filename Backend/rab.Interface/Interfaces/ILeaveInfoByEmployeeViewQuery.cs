using rab.Models;

namespace Interfaces;

public interface ILeaveInfoByEmployeeViewQuery
{
    Task<List<LeaveInfoByEmployeeView>> GetByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);

    /// <summary>Leave records for an employee where DurationFrom or DurationTo falls in the given year.</summary>
    Task<List<LeaveInfoByEmployeeView>> GetByEmployeeIdAndYearAsync(int employeeId, int year, CancellationToken cancellationToken = default);

    /// <summary>Summary: Type of Leave and count, for an employee in the given year.</summary>
    Task<List<LeaveInfoSummaryItem>> GetSummaryByEmployeeAndYearAsync(int employeeId, int year, CancellationToken cancellationToken = default);
}
