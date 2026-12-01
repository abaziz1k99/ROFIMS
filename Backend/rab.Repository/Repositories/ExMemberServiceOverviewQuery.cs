using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class ExMemberServiceOverviewQuery : IExMemberServiceOverviewQuery
{
    private readonly Entity _db;

    public ExMemberServiceOverviewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<EmployeeServiceOverview>> GetExMembersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.VwExMemberServiceOverview
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.ExMember)
            .Select(v => new EmployeeServiceOverview
            {
                EmployeeID = v.EmployeeID,
                ServiceId = v.ServiceId,
                RabId = v.RABID,
                PrefixId = v.PrefixId,
                Prefix = v.Prefix,
                NameEnglish = v.NameEnglish,
                AppointmentId = v.AppointmentId,
                Appointment = v.Appointment,
                MemberTypeId = v.MemberTypeId,
                MemberType = v.MemberType,
                MotherOrganizationId = v.MotherOrganizationId,
                MotherOrganization = v.MotherOrganization,
                ArmyRankId = v.ArmyRankId,
                ArmyRank = v.ArmyRank,
                CorpsId = v.CorpsId,
                Corps = v.Corps,
                TradeId = v.TradeId,
                Trade = v.Trade,
                TradeRemarks = v.TradeRemarks,
                GenderId = v.GenderId,
                Gender = v.Gender,
                DateOfCommission = v.DateOfCommission,
                DateOfJoiningInServiceTraining = v.DateOfJoiningInServiceTraining,
                MotherUnitId = v.MotherUnitId,
                MotherUnit = v.MotherUnit,
                Location = v.Location,
                RABUnitId = v.RABUnitId,
                RABUnit = v.RABUnit,
                Status = v.Status,
                PostingStatus = v.PostingStatus,
                JoiningDate = v.JoiningDate,
                PermanentDistrictType = v.PermanentDistrictType,
                PermanentDistrictTypeName = v.PermanentDistrictTypeName
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetExMembersPaginatedAsync(int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, CancellationToken cancellationToken = default)
    {
        var filtered = _db.VwExMemberServiceOverview
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.ExMember);

        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            filtered = filtered.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder
        var ordered = filtered
            .OrderBy(v => _db.MotherOrg.Where(o => o.OrgId == v.MotherOrganizationId).Select(o => o.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.ArmyRankId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.CorpsId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.TradeId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeServiceOverview>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var items = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .Select(v => new EmployeeServiceOverview
            {
                EmployeeID = v.EmployeeID,
                ServiceId = v.ServiceId,
                RabId = v.RABID,
                PrefixId = v.PrefixId,
                Prefix = v.Prefix,
                NameEnglish = v.NameEnglish,
                AppointmentId = v.AppointmentId,
                Appointment = v.Appointment,
                MemberTypeId = v.MemberTypeId,
                MemberType = v.MemberType,
                MotherOrganizationId = v.MotherOrganizationId,
                MotherOrganization = v.MotherOrganization,
                ArmyRankId = v.ArmyRankId,
                ArmyRank = v.ArmyRank,
                CorpsId = v.CorpsId,
                Corps = v.Corps,
                TradeId = v.TradeId,
                Trade = v.Trade,
                TradeRemarks = v.TradeRemarks,
                GenderId = v.GenderId,
                Gender = v.Gender,
                DateOfCommission = v.DateOfCommission,
                DateOfJoiningInServiceTraining = v.DateOfJoiningInServiceTraining,
                MotherUnitId = v.MotherUnitId,
                MotherUnit = v.MotherUnit,
                Location = v.Location,
                RABUnitId = v.RABUnitId,
                RABUnit = v.RABUnit,
                Status = v.Status,
                PostingStatus = v.PostingStatus,
                JoiningDate = v.JoiningDate,
                PermanentDistrictType = v.PermanentDistrictType,
                PermanentDistrictTypeName = v.PermanentDistrictTypeName
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetExMembersPaginatedWithFilterAsync(ServingMemberFilterRequest filter, int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, CancellationToken cancellationToken = default)
    {
        var baseQuery = _db.VwExMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.ExMember);

        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.RabId))
                baseQuery = baseQuery.Where(v => v.RABID != null && v.RABID.Contains(filter.RabId));
            if (!string.IsNullOrWhiteSpace(filter.ServiceId))
                baseQuery = baseQuery.Where(v => v.ServiceId != null && v.ServiceId.Contains(filter.ServiceId));
            if (!string.IsNullOrWhiteSpace(filter.NidId))
                baseQuery = baseQuery.Where(v => v.NID != null && v.NID.Contains(filter.NidId));
            if (!string.IsNullOrWhiteSpace(filter.NameBangla))
                baseQuery = baseQuery.Where(v => v.NameBangla != null && v.NameBangla.Contains(filter.NameBangla));
            if (!string.IsNullOrWhiteSpace(filter.NameEnglish))
                baseQuery = baseQuery.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(filter.NameEnglish));
            if (filter.MotherOrganizationId.HasValue && filter.MotherOrganizationId.Value > 0)
                baseQuery = baseQuery.Where(v => v.MotherOrganizationId == filter.MotherOrganizationId.Value);
            if (filter.RabUnitId.HasValue && filter.RabUnitId.Value > 0)
                baseQuery = baseQuery.Where(v => v.RABUnitId == filter.RabUnitId.Value);
            if (filter.RankId.HasValue && filter.RankId.Value > 0)
                baseQuery = baseQuery.Where(v => v.ArmyRankId == filter.RankId.Value);
            if (filter.CorpsId.HasValue && filter.CorpsId.Value > 0)
                baseQuery = baseQuery.Where(v => v.CorpsId == filter.CorpsId.Value);
            if (filter.TradeId.HasValue && filter.TradeId.Value > 0)
                baseQuery = baseQuery.Where(v => v.TradeId == filter.TradeId.Value);
            if (filter.JoiningDateFrom.HasValue)
                baseQuery = baseQuery.Where(v => v.RABServiceTo == null || v.RABServiceTo >= filter.JoiningDateFrom.Value);
            if (filter.JoiningDateTo.HasValue)
                baseQuery = baseQuery.Where(v => v.RABServiceFrom == null || v.RABServiceFrom <= filter.JoiningDateTo.Value);
            if (filter.PermanentDistrictType.HasValue && filter.PermanentDistrictType.Value > 0)
                baseQuery = baseQuery.Where(v => v.PermanentDistrictType == filter.PermanentDistrictType.Value);
            if (filter.WifePermanentDistrictType.HasValue && filter.WifePermanentDistrictType.Value > 0)
            {
                // A member can have multiple wives; the view only projects ONE wife's
                // permanent district (OUTER APPLY TOP 1), so a direct == comparison
                // misses members whose other wife matches. Match if ANY active
                // WifePermanent address has the selected district.
                var wifeDistrict = filter.WifePermanentDistrictType.Value;
                baseQuery = baseQuery.Where(v => _db.AddressInfo.Any(a =>
                    a.EmployeeID == v.EmployeeID
                    && (a.LocationType == "SpousePermanent" || a.LocationType == "WifePermanent")
                    && a.Active
                    && a.DistrictType == wifeDistrict));
            }
            if (filter.AppointmentId.HasValue && filter.AppointmentId.Value > 0)
                baseQuery = baseQuery.Where(v => v.AppointmentId == filter.AppointmentId.Value);
        }

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder
        var ordered = baseQuery
            .OrderBy(v => _db.MotherOrg.Where(o => o.OrgId == v.MotherOrganizationId).Select(o => o.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.ArmyRankId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.CorpsId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.TradeId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeServiceOverview>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var list = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .Select(v => new EmployeeServiceOverview
            {
                EmployeeID = v.EmployeeID,
                ServiceId = v.ServiceId,
                RabId = v.RABID,
                PrefixId = v.PrefixId,
                Prefix = v.Prefix,
                NameEnglish = v.NameEnglish,
                AppointmentId = v.AppointmentId,
                Appointment = v.Appointment,
                MemberTypeId = v.MemberTypeId,
                MemberType = v.MemberType,
                MotherOrganizationId = v.MotherOrganizationId,
                MotherOrganization = v.MotherOrganization,
                ArmyRankId = v.ArmyRankId,
                ArmyRank = v.ArmyRank,
                CorpsId = v.CorpsId,
                Corps = v.Corps,
                TradeId = v.TradeId,
                Trade = v.Trade,
                TradeRemarks = v.TradeRemarks,
                GenderId = v.GenderId,
                Gender = v.Gender,
                DateOfCommission = v.DateOfCommission,
                DateOfJoiningInServiceTraining = v.DateOfJoiningInServiceTraining,
                MotherUnitId = v.MotherUnitId,
                MotherUnit = v.MotherUnit,
                Location = v.Location,
                RABUnitId = v.RABUnitId,
                RABUnit = v.RABUnit,
                Status = v.Status,
                PostingStatus = v.PostingStatus,
                JoiningDate = v.JoiningDate,
                PermanentDistrictType = v.PermanentDistrictType,
                PermanentDistrictTypeName = v.PermanentDistrictTypeName
            })
            .ToListAsync(cancellationToken);

        return (list, totalCount);
    }
}
