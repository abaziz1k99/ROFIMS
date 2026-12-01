using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class SupernumeraryEmpProfileQuery : ISupernumeraryEmpProfileQuery
{
    private readonly Entity _db;

    public SupernumeraryEmpProfileQuery(Entity db)
    {
        _db = db;
    }

    public async Task<SupernumeraryEmpProfile?> GetAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var overview = await _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EmployeeID == employeeId, cancellationToken);
        if (overview == null)
            return null;

        var personal = await _db.PersonalInfo
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EmployeeID == employeeId, cancellationToken);

        var addresses = await _db.AddressInfo
            .AsNoTracking()
            .Where(x => x.EmployeeID == employeeId && x.Active)
            .OrderByDescending(x => x.AddressId)
            .ToListAsync(cancellationToken);

        var divIds = addresses.Select(a => a.DivisionType).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var distIds = addresses.Select(a => a.DistrictType).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var thanaIds = addresses.Select(a => a.ThanaType).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var poIds = addresses.Select(a => a.PostOfficeType).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var divisionLookup = divIds.Count > 0 ? await _db.CommonCode.AsNoTracking().Where(c => c.CodeType == "Division" && divIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? "", cancellationToken) : new Dictionary<int, string>();
        var districtLookup = distIds.Count > 0 ? await _db.CommonCode.AsNoTracking().Where(c => c.CodeType == "District" && distIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? "", cancellationToken) : new Dictionary<int, string>();
        var thanaLookup = thanaIds.Count > 0 ? await _db.CommonCode.AsNoTracking().Where(c => (c.CodeType == "Thana" || c.CodeType == "Upazila") && thanaIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? "", cancellationToken) : new Dictionary<int, string>();
        var postOfficeLookup = poIds.Count > 0 ? await _db.CommonCode.AsNoTracking().Where(c => c.CodeType == "PostOffice" && poIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? "", cancellationToken) : new Dictionary<int, string>();

        var profile = new SupernumeraryEmpProfile
        {
            EmployeeID = overview.EmployeeID,
            ServiceId = overview.ServiceId,
            RabId = overview.RabId,
            Name = overview.NameEnglish,
            Corps = overview.Corps,
            TypeOfMember = overview.MemberType,
            Rank = overview.ArmyRank,
            CorpsName = overview.Corps,
            Trade = overview.Trade ?? "N/A",
            MotherOrganization = overview.MotherOrganization,
            LastUnit = overview.MotherUnit,
            Location = overview.Location,
            Appointment = overview.Appointment,
            DateOfJoiningInRAB = personal?.JoiningDate?.ToString("dd-MM-yyyy")
        };

        profile.OwnPermanentAddress = MapAddress(addresses.FirstOrDefault(a => string.Equals(a.LocationType, "Permanent", StringComparison.OrdinalIgnoreCase)), divisionLookup, districtLookup, thanaLookup, postOfficeLookup);
        profile.OwnPresentAddress = MapAddress(addresses.FirstOrDefault(a => string.Equals(a.LocationType, "Present", StringComparison.OrdinalIgnoreCase)), divisionLookup, districtLookup, thanaLookup, postOfficeLookup);
        profile.SpousePermanentAddress = MapAddress(addresses.FirstOrDefault(a => string.Equals(a.LocationType, "WifePermanent", StringComparison.OrdinalIgnoreCase)), divisionLookup, districtLookup, thanaLookup, postOfficeLookup);
        profile.SpousePresentAddress = MapAddress(addresses.FirstOrDefault(a => string.Equals(a.LocationType, "WifePresent", StringComparison.OrdinalIgnoreCase)), divisionLookup, districtLookup, thanaLookup, postOfficeLookup);

        var relieverRows = await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.RelieverId == employeeId)
            .ToListAsync(cancellationToken);
        profile.HasRelievers = relieverRows.Count > 0;

        if (relieverRows.Count > 0)
        {
            var relieverIds = relieverRows.Select(r => r.EmployeeID).Distinct().ToList();
            var relieverAppointments = await _db.EmployeeInfo
                .AsNoTracking()
                .Where(e => relieverIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, e.Appointment })
                .ToListAsync(cancellationToken);
            var appointmentIds = relieverAppointments.Select(x => x.Appointment).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
            var appointmentLookup = appointmentIds.Count > 0
                ? await _db.CommonCode.AsNoTracking().Where(c => c.CodeType == "AppointmentCategory" && appointmentIds.Contains(c.CodeId)).ToDictionaryAsync(c => c.CodeId, c => c.CodeValueEN ?? "", cancellationToken)
                : new Dictionary<int, string>();
            var empToAppointment = relieverAppointments.ToDictionary(x => x.EmployeeID, x => x.Appointment);

            foreach (var r in relieverRows)
            {
                var appId = empToAppointment.GetValueOrDefault(r.EmployeeID);
                profile.Relievers.Add(new RelieverRow
                {
                    EmployeeID = r.EmployeeID,
                    ServiceId = r.PrefixName != null ? $"{r.PrefixName} - {r.ServiceId}" : r.ServiceId ?? "-",
                    Rank = r.RankName ?? "-",
                    Corps = r.CorpsName ?? "-",
                    Trade = r.TradeName ?? "-",
                    Name = r.FullNameEN ?? "-",
                    WingBattalion = r.MotherUnitName ?? "-",
                    Appointment = appId.HasValue && appointmentLookup.TryGetValue(appId.Value, out var appName) ? appName : "-"
                });
            }
        }

        // Who relieves this employee (RelieverId from EmployeeInfo); also get ProfileImages for profile image.
        var empInfo = await _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.EmployeeID == employeeId)
            .Select(e => new { e.RelieverId, e.ProfileImages, e.LastMotherUnitDistrictId })
            .FirstOrDefaultAsync(cancellationToken);
        profile.ProfileImages = empInfo?.ProfileImages ?? "";

        // Resolve last unit district name from EmployeeInfo.LastMotherUnitDistrictId
        if (empInfo?.LastMotherUnitDistrictId.HasValue == true)
        {
            var districtName = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "District" && c.CodeId == empInfo.LastMotherUnitDistrictId.Value)
                .Select(c => c.CodeValueEN)
                .FirstOrDefaultAsync(cancellationToken);
            if (!string.IsNullOrEmpty(districtName))
                profile.Location = districtName;
        }
        if (empInfo?.RelieverId.HasValue == true)
        {
            var relieverRow = await _db.VwEmployeeList
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.EmployeeID == empInfo.RelieverId.Value, cancellationToken);
            if (relieverRow != null)
            {
                var relieverAppointments = await _db.EmployeeInfo
                    .AsNoTracking()
                    .Where(e => e.EmployeeID == relieverRow.EmployeeID)
                    .Select(e => new { e.Appointment })
                    .FirstOrDefaultAsync(cancellationToken);
                var appointmentName = "-";
                if (relieverAppointments?.Appointment.HasValue == true)
                {
                    var app = await _db.CommonCode.AsNoTracking()
                        .Where(c => c.CodeType == "AppointmentCategory" && c.CodeId == relieverAppointments.Appointment.Value)
                        .Select(c => c.CodeValueEN)
                        .FirstOrDefaultAsync(cancellationToken);
                    appointmentName = app ?? "-";
                }
                profile.RelievedBy = new RelievedByInfo
                {
                    EmployeeID = relieverRow.EmployeeID,
                    ServiceId = relieverRow.PrefixName != null ? $"{relieverRow.PrefixName} - {relieverRow.ServiceId}" : relieverRow.ServiceId ?? "-",
                    Rank = relieverRow.RankName ?? "-",
                    Corps = relieverRow.CorpsName ?? "-",
                    Trade = relieverRow.TradeName ?? "-",
                    Name = relieverRow.FullNameEN ?? "-",
                    WingBattalion = relieverRow.MotherUnitName ?? "-",
                    Appointment = appointmentName
                };
            }
        }

        return profile;
    }

    private static AddressBlock MapAddress(
        AddressInfo addr,
        IReadOnlyDictionary<int, string> divisionLookup,
        IReadOnlyDictionary<int, string> districtLookup,
        IReadOnlyDictionary<int, string> thanaLookup,
        IReadOnlyDictionary<int, string> postOfficeLookup)
    {
        if (addr == null)
            return new AddressBlock();
        return new AddressBlock
        {
            VillageArea = addr.HouseRoad ?? addr.AddressAreaEN ?? "",
            District = addr.DistrictType.HasValue && districtLookup.TryGetValue(addr.DistrictType.Value, out var d) ? d : "",
            PostOffice = addr.PostOfficeType.HasValue && postOfficeLookup.TryGetValue(addr.PostOfficeType.Value, out var po) ? po : "",
            Division = addr.DivisionType.HasValue && divisionLookup.TryGetValue(addr.DivisionType.Value, out var div) ? div : "",
            UpazilaThana = addr.ThanaType.HasValue && thanaLookup.TryGetValue(addr.ThanaType.Value, out var t) ? t : ""
        };
    }
}
