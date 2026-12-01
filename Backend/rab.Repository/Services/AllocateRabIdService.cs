using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class AllocateRabIdService : IAllocateRabIdService
{
    private readonly Entity _db;

    public AllocateRabIdService(Entity db)
    {
        _db = db;
    }

    public async Task<List<AllocateRabIdResultItem>> AllocateRabIdForEmployeesAsync(
        List<int> employeeIds,
        CancellationToken cancellationToken = default)
    {
        var results = new List<AllocateRabIdResultItem>();
        if (employeeIds == null || employeeIds.Count == 0)
            return results;

        // Process in list order: allocation priority is determined by caller (list already ordered by JoiningDate, then SortOrder).
        //
        // Batch path: many EmployeeInfo/RabIdSerial rows are written inside one explicit transaction.
        // Auditing is suppressed here for two reasons: (1) per the audit policy we do not write one
        // audit row per record inside a giant transaction (performance), and (2) the audit interceptor's
        // in-transaction audit-save would otherwise re-enter this open transaction's connection and throw
        // "A second operation was started on this context instance".
        using var auditOff = AuditSuppressor.Suppress();

        // The DbContext is configured with EnableRetryOnFailure (SqlServerRetryingExecutionStrategy),
        // which rejects user-initiated transactions unless they run through the execution strategy so
        // the whole transaction can be retried as one unit. results is repopulated inside the delegate
        // so a transient-failure retry does not double-append.
        var strategy = _db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            results.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                foreach (var employeeId in employeeIds)
            {
                var item = new AllocateRabIdResultItem { EmployeeId = employeeId };
                try
                {
                    var employee = await _db.EmployeeInfo
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);
                    if (employee == null)
                    {
                        item.ErrorMessage = "Employee not found.";
                        results.Add(item);
                        continue;
                    }
                    if (employee.RABID != null && employee.RABID.Trim() != "")
                    {
                        item.ErrorMessage = "Employee already has a RAB ID.";
                        results.Add(item);
                        continue;
                    }
                    var employeeTypeId = employee.MemberType ?? employee.OfficerType;
                    if (employeeTypeId == null)
                    {
                        item.ErrorMessage = "Employee has no Employee Type (Member Type).";
                        results.Add(item);
                        continue;
                    }

                    // A given EmployeeType can have several RabIdSerial rows, each scoped to a set of
                    // Mother Orgs (e.g. ORs + Police/Ansar uses the 700000 series while ORs + Army/Navy/
                    // AirForce/BGB uses 440000). Match on BOTH EmployeeType and the employee's Mother Org;
                    // selecting on EmployeeType alone would hand every ORs member the first row found.
                    var candidates = await _db.RabIdSerial
                        .Where(r => r.EmployeeTypeId == employeeTypeId.Value)
                        .ToListAsync(cancellationToken);
                    var serial = SelectSerialForOrg(candidates, employee.OrgId);
                    if (serial == null)
                    {
                        item.ErrorMessage = candidates.Count == 0
                            ? $"No RAB ID serial configured for EmployeeTypeId {employeeTypeId.Value}. Add a row in RabIdSerial for this Employee Type."
                            : $"No RAB ID serial configured for EmployeeTypeId {employeeTypeId.Value} and Mother Org {employee.OrgId}. Add or update a row in RabIdSerial covering this Mother Org.";
                        results.Add(item);
                        continue;
                    }

                    int nextId = (serial.CurrentId ?? serial.MinId - 1) + 1;

                    serial.CurrentId = nextId;
                    var empToUpdate = await _db.EmployeeInfo
                        .FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);
                    if (empToUpdate != null)
                    {
                        empToUpdate.RABID = nextId.ToString();
                    }

                    await _db.SaveChangesAsync(cancellationToken);
                    item.RABID = nextId.ToString();
                    results.Add(item);
                }
                catch (Exception ex)
                {
                    item.ErrorMessage = ex.Message;
                    results.Add(item);
                }
            }

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        return results;
    }

    /// <summary>
    /// Picks the RabIdSerial row for a given Mother Org. Prefers a row that explicitly lists the
    /// org in its comma-separated MotherOrgIds; falls back to a row that applies to all orgs
    /// (empty/null MotherOrgIds). Returns null when neither exists.
    /// </summary>
    private static RabIdSerial SelectSerialForOrg(List<RabIdSerial> candidates, int? orgId)
    {
        if (candidates == null || candidates.Count == 0)
            return null;

        if (orgId != null)
        {
            var specific = candidates.FirstOrDefault(r => ParseOrgIds(r.MotherOrgIds).Contains(orgId.Value));
            if (specific != null)
                return specific;
        }

        // Fallback: a row that applies to all orgs (no MotherOrgIds configured).
        return candidates.FirstOrDefault(r => ParseOrgIds(r.MotherOrgIds).Count == 0);
    }

    private static List<int> ParseOrgIds(string motherOrgIds)
    {
        if (string.IsNullOrWhiteSpace(motherOrgIds))
            return new List<int>();

        return motherOrgIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var n) ? (int?)n : null)
            .Where(n => n != null)
            .Select(n => n!.Value)
            .ToList();
    }
}
