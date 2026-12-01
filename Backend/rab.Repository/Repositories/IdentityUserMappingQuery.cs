using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories
{
    public class IdentityUserMappingQuery : IIdentityUserMappingQuery
    {
        private readonly Entity _db;

        public IdentityUserMappingQuery(Entity db)
        {
            _db = db;
        }

        public async Task<List<IdentityUserMappingDto>> GetMappingDtosAsync()
        {
            var mappings = await _db.IdentityUserMapping.AsNoTracking().ToListAsync();
            if (mappings == null || mappings.Count == 0)
                return new List<IdentityUserMappingDto>();

            var employeeIds = mappings.Select(m => m.EmployeeId).Distinct().ToList();
            var employees = await _db.VwEmployeeSearchInfo
                .AsNoTracking()
                .Where(e => employeeIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, e.FullNameEN, e.FullNameBN, e.RABID, e.ServiceId, e.Rank, e.RankBN, e.MemberType, e.Appointment, e.AppointmentBN })
                .ToListAsync();

            var empDict = employees.ToDictionary(e => e.EmployeeID);

            return mappings.Select(m => new IdentityUserMappingDto
            {
                UserId = m.IdentityUserId,
                Email = null,
                UserName = null,
                EmployeeId = m.EmployeeId,
                EmployeeName = empDict.TryGetValue(m.EmployeeId, out var emp) ? emp.FullNameEN : null,
                EmployeeNameBN = empDict.TryGetValue(m.EmployeeId, out var empBn) ? empBn.FullNameBN : null,
                RABID = empDict.TryGetValue(m.EmployeeId, out var e2) ? e2.RABID : null,
                ServiceId = empDict.TryGetValue(m.EmployeeId, out var e3) ? e3.ServiceId : null,
                Rank = empDict.TryGetValue(m.EmployeeId, out var e4) ? e4.Rank : null,
                RankBN = empDict.TryGetValue(m.EmployeeId, out var rankBn) ? rankBn.RankBN : null,
                MemberType = empDict.TryGetValue(m.EmployeeId, out var e5) ? e5.MemberType : null,
                Appointment = empDict.TryGetValue(m.EmployeeId, out var e6) ? e6.Appointment : null,
                AppointmentBN = empDict.TryGetValue(m.EmployeeId, out var appointmentBn) ? appointmentBn.AppointmentBN : null
            }).ToList();
        }

        public async Task<string> GetUserIdByEmployeeIdAsync(int employeeId)
        {
            var mapping = await _db.IdentityUserMapping.AsNoTracking()
                .FirstOrDefaultAsync(m => m.EmployeeId == employeeId);
            return mapping?.IdentityUserId;
        }

        public async Task<int?> GetEmployeeIdByUserIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return null;
            var mapping = await _db.IdentityUserMapping.AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdentityUserId == userId);
            return mapping?.EmployeeId;
        }

        public async Task<List<EmployeeDropdownDto>> GetEmployeesForDropdownAsync(string search = null)
        {
            var q = _db.VwEmployeeSearchInfo.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(e =>
                    (e.FullNameEN != null && e.FullNameEN.ToLower().Contains(s)) ||
                    (e.RABID != null && e.RABID.ToLower().Contains(s)) ||
                    (e.ServiceId != null && e.ServiceId.ToLower().Contains(s)));
            }

            return await q
                .OrderBy(e => e.FullNameEN)
                .Take(2000)
                .Select(e => new EmployeeDropdownDto { EmployeeID = e.EmployeeID, FullNameEN = e.FullNameEN, RABID = e.RABID, ServiceId = e.ServiceId, Rank = e.Rank, MemberType = e.MemberType })
                .ToListAsync();
        }

        public async Task<List<ApprovalPersonDropdownDto>> GetMappedEmployeesForDropdownAsync(string search = null)
        {
            // Join the search view (instead of EmployeeInfo) so Rank / MemberType come as
            // resolved display names, not CommonCode ids.
            var q = _db.IdentityUserMapping.AsNoTracking()
                .Join(_db.VwEmployeeSearchInfo.AsNoTracking(),
                    m => m.EmployeeId,
                    e => e.EmployeeID,
                    (m, e) => e);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(e =>
                    (e.FullNameEN != null && e.FullNameEN.ToLower().Contains(s)) ||
                    (e.RABID != null && e.RABID.ToLower().Contains(s)) ||
                    (e.ServiceId != null && e.ServiceId.ToLower().Contains(s)));
            }

            var rows = await q.OrderBy(e => e.FullNameEN)
                .Select(e => new { e.EmployeeID, e.FullNameEN, e.FullNameBN, e.RABID, e.ServiceId, e.Rank, e.MemberType, e.Appointment })
                .ToListAsync();

            // Label order: Rank Name (Appointment) | SVC | RAB
            return rows.Select(e =>
            {
                var name = !string.IsNullOrWhiteSpace(e.FullNameEN) ? e.FullNameEN : e.FullNameBN;

                // First segment: "Rank Name (Appointment)"
                var head = new List<string>();
                if (!string.IsNullOrWhiteSpace(e.Rank)) head.Add(e.Rank);
                if (!string.IsNullOrWhiteSpace(name)) head.Add(name);
                var headText = string.Join(" ", head);
                if (!string.IsNullOrWhiteSpace(e.Appointment))
                    headText = string.IsNullOrWhiteSpace(headText) ? $"({e.Appointment})" : $"{headText} ({e.Appointment})";

                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(headText)) parts.Add(headText);
                if (!string.IsNullOrWhiteSpace(e.ServiceId)) parts.Add($"SVC: {e.ServiceId}");
                if (!string.IsNullOrWhiteSpace(e.RABID)) parts.Add($"RAB: {e.RABID}");
                return new ApprovalPersonDropdownDto { Value = e.EmployeeID, Label = string.Join(" | ", parts) };
            }).ToList();
        }
    }
}
