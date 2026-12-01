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

public class DynamicSearchQuery : IDynamicSearchQuery
{
    private readonly Entity _db;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public DynamicSearchQuery(
        Entity db,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _db = db;
        _memberTypeAccessQuery = memberTypeAccessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<(List<DynamicSearchEmployeeView> Items, int TotalCount, bool OrgScopeRestricted)> SearchEmployeesAsync(
        DynamicSearchRequest request, string currentUserId, CancellationToken cancellationToken = default)
    {
        var query = _db.VwDynamicSearchEmployee.AsNoTracking().AsQueryable();

        // Resolve caller's access scope. Fail-OPEN: when both lists are
        // empty the user is unrestricted (admin) and sees everything.
        var allowedMemberTypeIds = new List<int>();
        var allowedRabUnitIds = new List<int>();
        if (!string.IsNullOrWhiteSpace(currentUserId))
        {
            allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(currentUserId);
            allowedRabUnitIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(currentUserId);
        }
        // Force "Servings" only when the user is org-tree-restricted.
        // Member-type access alone doesn't need this lock — a member type's
        // records exist across every PostingStatus, so honouring the
        // PostingStatusFilter for member-type-only users (and for users
        // with all member types listed explicitly = "full access") is
        // correct. Org-tree access IS Servings-specific because the RAB
        // org tree only covers serving members.
        var isOrgScoped = allowedRabUnitIds.Count > 0;
        if (isOrgScoped)
            query = query.Where(v => v.PostingStatus == "Servings");
        else if (!string.IsNullOrWhiteSpace(request.PostingStatusFilter))
        {
            // "Pending" in the FE dropdown means "anyone pending for
            // joining" — the DB has both "Pending" and "PendingForJoining"
            // rows (legacy split), and the user expects both to match.
            // See ReportQuery.SupernumeraryStatuses for the canonical pair.
            if (request.PostingStatusFilter == "Pending")
                query = query.Where(v => v.PostingStatus == "Pending" || v.PostingStatus == "PendingForJoining");
            else
                query = query.Where(v => v.PostingStatus == request.PostingStatusFilter);
        }

        if (allowedMemberTypeIds.Count > 0)
            query = query.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        if (allowedRabUnitIds.Count > 0)
        {
            // `allowedRabUnitIds` is the descendant closure of the user's
            // selected nodes — see EmployeeServiceOverviewQuery for the
            // canonical version of this filter. An employee is in scope
            // if ANY of their assigned hierarchy levels matches.
            query = query.Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)));
        }

        // Pre-resolve "N/A" CodeIds for Corps and Trade if the user picked
        // the collapsed sentinel (-1) on either. The field-definitions
        // handler emits one synthetic "N/A" option per CodeType; here we
        // expand it back to the full set of underlying CodeIds for an
        // IN match below.
        List<int> naCorpsIds = null;
        List<int> naTradeIds = null;
        if (request.Criteria != null)
        {
            var needsNaCorps = request.Criteria.Any(c => c.FieldKey == "corps" && c.IdValue == -1);
            var needsNaTrade = request.Criteria.Any(c => c.FieldKey == "trade" && c.IdValue == -1);
            if (needsNaCorps)
                naCorpsIds = await _db.CommonCode.AsNoTracking()
                    .Where(c => c.CodeType == "Corps" && c.Status == true
                             && (c.CodeValueEN == "N/A" || c.CodeValueEN == "NA"))
                    .Select(c => c.CodeId).ToListAsync(cancellationToken);
            if (needsNaTrade)
                naTradeIds = await _db.CommonCode.AsNoTracking()
                    .Where(c => c.CodeType == "Trade" && c.Status == true
                             && (c.CodeValueEN == "N/A" || c.CodeValueEN == "NA"))
                    .Select(c => c.CodeId).ToListAsync(cancellationToken);
        }

        // Apply dynamic criteria
        if (request.Criteria != null)
        {
            foreach (var criterion in request.Criteria)
            {
                var fieldDef = SearchFieldRegistry.GetField(criterion.FieldKey);
                if (fieldDef == null || fieldDef.Category != SearchCategory.Employee)
                    continue;

                query = ApplyEmployeeCriterion(query, fieldDef, criterion, naCorpsIds, naTradeIds);
            }
        }

        // Order: Mother Org SortOrder → Rank SortOrder → Corps SortOrder →
        // Trade SortOrder → ServiceId → EmployeeID (stable tie-break).
        // Sorting by raw EmployeeID surfaces rows in insert order, which has
        // no relation to the curated seniority hierarchy editors maintain in
        // CommonCode/MotherOrg. Subquery lookups hit single-key indexes so
        // SQL Server folds them into the seek plan.
        query = query
            .OrderBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.CorpsId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.TradeId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<DynamicSearchEmployeeView>(), 0, isOrgScoped);

        var page = Math.Max(1, request.Pagination?.page_no ?? 1);
        // 10000 hard upper bound — large enough for "All records" on any
        // realistic roster, small enough to guard against runaway payloads.
        // Matches the report pipeline cap.
        var take = Math.Max(1, Math.Min(10000, (int)(request.Pagination?.row_per_page ?? 20)));

        var items = await query
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount, isOrgScoped);
    }

    public async Task<(List<DynamicSearchOfficeView> Items, int TotalCount)> SearchOfficeAsync(
        DynamicSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = _db.VwDynamicSearchOffice.AsNoTracking().AsQueryable();

        // Apply dynamic criteria
        if (request.Criteria != null)
        {
            foreach (var criterion in request.Criteria)
            {
                var fieldDef = SearchFieldRegistry.GetField(criterion.FieldKey);
                if (fieldDef == null || fieldDef.Category != SearchCategory.OfficeManagement)
                    continue;

                query = ApplyOfficeCriterion(query, fieldDef, criterion);
            }
        }

        query = query.OrderByDescending(v => v.CreatedDate);

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<DynamicSearchOfficeView>(), 0);

        var page = Math.Max(1, request.Pagination?.page_no ?? 1);
        // 10000 hard upper bound — large enough for "All records" on any
        // realistic roster, small enough to guard against runaway payloads.
        // Matches the report pipeline cap.
        var take = Math.Max(1, Math.Min(10000, (int)(request.Pagination?.row_per_page ?? 20)));

        var items = await query
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    private static IQueryable<DynamicSearchEmployeeView> ApplyEmployeeCriterion(
        IQueryable<DynamicSearchEmployeeView> query,
        SearchFieldDefinition fieldDef,
        DynamicSearchCriterion criterion,
        List<int> naCorpsIds = null,
        List<int> naTradeIds = null)
    {
        var prop = fieldDef.EntityProperty;

        switch (fieldDef.FieldType)
        {
            case SearchFieldType.Text when !string.IsNullOrWhiteSpace(criterion.TextValue):
                if (prop == "NameEnglish")
                {
                    // Phonetic match: normalize the user's input the same way the
                    // stored PhoneticKey was, then substring-match. Falls back to a
                    // literal Contains so partial typed names still match while a
                    // user is still typing (and as a safety net if PhoneticKey is
                    // somehow empty for a row).
                    var phonetic = NamePhoneticNormalizer.Normalize(criterion.TextValue);
                    var literal = criterion.TextValue;
                    query = string.IsNullOrEmpty(phonetic)
                        ? query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(literal))
                        : query.Where(v =>
                            (v.NameEnglish != null && v.NameEnglish.Contains(literal)) ||
                            (v.NameEnglishPhonetic != null && v.NameEnglishPhonetic.Contains(phonetic)));
                    break;
                }
                query = prop switch
                {
                    "RABID"            => query.Where(v => v.RABID != null && v.RABID.Contains(criterion.TextValue)),
                    "ServiceId"        => query.Where(v => v.ServiceId != null && v.ServiceId.Contains(criterion.TextValue)),
                    // NID search matches BOTH new NID and the legacy NIDOld
                    // column — the registry no longer exposes a separate
                    // "Old NID" field; the single NID picker hits both.
                    "NID"              => query.Where(v =>
                                            (v.NID != null && v.NID.Contains(criterion.TextValue))
                                         || (v.NIDOld != null && v.NIDOld.Contains(criterion.TextValue))),
                    "NameBangla"       => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(criterion.TextValue)),
                    // Mobile No search matches BOTH personal MobileNo and
                    // MobileNoOfficial — the registry no longer exposes a
                    // separate "Mobile No (Official)" field; the single
                    // picker hits both columns (same idea as NID + NIDOld).
                    "MobileNo"         => query.Where(v =>
                                            (v.MobileNo != null && v.MobileNo.Contains(criterion.TextValue))
                                         || (v.MobileNoOfficial != null && v.MobileNoOfficial.Contains(criterion.TextValue))),
                    "Email"            => query.Where(v => v.Email != null && v.Email.Contains(criterion.TextValue)),
                    "BloodGroup"       => query.Where(v => v.BloodGroup != null && v.BloodGroup.Contains(criterion.TextValue)),
                    "TradeRemarks"     => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(criterion.TextValue)),
                    "Location"         => query.Where(v => v.Location != null && v.Location.Contains(criterion.TextValue)),
                    "PassportNo"       => query.Where(v => v.PassportNo != null && v.PassportNo.Contains(criterion.TextValue)),
                    "IdentificationMark" => query.Where(v => v.IdentificationMark != null && v.IdentificationMark.Contains(criterion.TextValue)),
                    "EmergencyContact" => query.Where(v => v.EmergencyContact != null && v.EmergencyContact.Contains(criterion.TextValue)),
                    "DrivingLicenseNo" => query.Where(v => v.DrivingLicenseNo != null && v.DrivingLicenseNo.Contains(criterion.TextValue)),
                    "ServiceIdCardNo"  => query.Where(v => v.ServiceIdCardNo != null && v.ServiceIdCardNo.Contains(criterion.TextValue)),
                    "PersonalBatch"    => query.Where(v => v.PersonalBatch != null && v.PersonalBatch.Contains(criterion.TextValue)),
                    "InvestigationExpDetails" => query.Where(v => v.InvestigationExpDetails != null && v.InvestigationExpDetails.Contains(criterion.TextValue)),
                    "Awards"           => query.Where(v => v.Awards != null && v.Awards.Contains(criterion.TextValue)),
                    "SpecialQualifications" => query.Where(v => v.SpecialQualifications != null && v.SpecialQualifications.Contains(criterion.TextValue)),
                    "PresentStatus"    => query.Where(v => v.PresentStatus != null && v.PresentStatus.Contains(criterion.TextValue)),
                    _ => query
                };
                break;

            // IsStringId picks — Blood Group / Present Status (exact match,
            // values come from a hardcoded enum) and Awards /
            // SpecialQualifications (Contains match — DB column stores a
            // single label or a CSV of labels).
            case SearchFieldType.ExactId when fieldDef.IsStringId && !string.IsNullOrWhiteSpace(criterion.StringIdValue):
                query = prop switch
                {
                    "BloodGroup"            => query.Where(v => v.BloodGroup == criterion.StringIdValue),
                    "PresentStatus"         => query.Where(v => v.PresentStatus == criterion.StringIdValue),
                    "Awards"                => query.Where(v => v.Awards != null && v.Awards.Contains(criterion.StringIdValue)),
                    "SpecialQualifications" => query.Where(v => v.SpecialQualifications != null && v.SpecialQualifications.Contains(criterion.StringIdValue)),
                    _ => query
                };
                break;

            // Bool/int "Yes/No" flags accept 0 as a valid pick (= "No"),
            // so handle them BEFORE the standard `> 0` ExactId branch.
            case SearchFieldType.ExactId when criterion.IdValue.HasValue && IsYesNoProp(prop):
                {
                    var yes = criterion.IdValue.Value != 0;
                    query = prop switch
                    {
                        "LeavingStatus"       => query.Where(v => v.LeavingStatus == yes),
                        // Tribal / FreedomFighter are int? — "Yes" == any non-null/non-zero value.
                        "Tribal"              => yes ? query.Where(v => v.Tribal != null && v.Tribal != 0) : query.Where(v => v.Tribal == null || v.Tribal == 0),
                        "FreedomFighter"      => yes ? query.Where(v => v.FreedomFighter != null && v.FreedomFighter != 0) : query.Where(v => v.FreedomFighter == null || v.FreedomFighter == 0),
                        _ => query
                    };
                    break;
                }

            // N/A sentinel for Corps/Trade — picked when the user chose the
            // collapsed "N/A" option in the dropdown. Expand to an IN match
            // against the underlying CodeIds pre-resolved by the caller.
            case SearchFieldType.ExactId when criterion.IdValue == -1 && prop == "CorpsId":
                if (naCorpsIds != null && naCorpsIds.Count > 0)
                    query = query.Where(v => v.CorpsId != null && naCorpsIds.Contains(v.CorpsId.Value));
                break;
            case SearchFieldType.ExactId when criterion.IdValue == -1 && prop == "TradeId":
                if (naTradeIds != null && naTradeIds.Count > 0)
                    query = query.Where(v => v.TradeId != null && naTradeIds.Contains(v.TradeId.Value));
                break;

            case SearchFieldType.ExactId when criterion.IdValue.HasValue && criterion.IdValue.Value > 0:
                query = prop switch
                {
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == criterion.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == criterion.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == criterion.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == criterion.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == criterion.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == criterion.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == criterion.IdValue.Value),
                    "PermanentDistrictType" => query.Where(v => v.PermanentDistrictType == criterion.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == criterion.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == criterion.IdValue.Value),
                    "PrefixId"             => query.Where(v => v.PrefixId == criterion.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == criterion.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == criterion.IdValue.Value),
                    // Professional/Personal Qualification are now CSV of CommonCode ids
                    // (multi-select) — match membership with ',' padding so "5" != "15".
                    "ProfessionalQualification" => query.Where(v =>
                        v.ProfessionalQualification != null
                        && ("," + v.ProfessionalQualification + ",").Contains("," + criterion.IdValue.Value + ",")),
                    "PersonalQualification" => query.Where(v =>
                        v.PersonalQualification != null
                        && ("," + v.PersonalQualification + ",").Contains("," + criterion.IdValue.Value + ",")),
                    "LastEducationalQualification" => query.Where(v => v.LastEducationalQualification == criterion.IdValue.Value),
                    "MedicalCategory"      => query.Where(v => v.MedicalCategory == criterion.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == criterion.IdValue.Value),
                    _ => query
                };
                break;

            case SearchFieldType.DateRange:
                if (criterion.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB >= criterion.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate >= criterion.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= criterion.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= criterion.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom >= criterion.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo >= criterion.DateFrom.Value),
                        _ => query
                    };
                }
                if (criterion.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB <= criterion.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate <= criterion.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= criterion.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= criterion.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom <= criterion.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo <= criterion.DateTo.Value),
                        _ => query
                    };
                }
                break;
        }

        return query;
    }

    /// <summary>
    /// Boolean / Yes-No flag properties — values 0 and 1 are both
    /// meaningful (No / Yes), so the standard `IdValue > 0` ExactId
    /// guard would silently drop "No" picks. The criterion handler
    /// routes these props through a dedicated branch that accepts 0.
    /// </summary>
    private static bool IsYesNoProp(string prop) =>
        prop is "LeavingStatus" or "Tribal" or "FreedomFighter";

    private static IQueryable<DynamicSearchOfficeView> ApplyOfficeCriterion(
        IQueryable<DynamicSearchOfficeView> query,
        SearchFieldDefinition fieldDef,
        DynamicSearchCriterion criterion)
    {
        var prop = fieldDef.EntityProperty;

        switch (fieldDef.FieldType)
        {
            case SearchFieldType.Text when !string.IsNullOrWhiteSpace(criterion.TextValue):
                query = prop switch
                {
                    "ReferenceNo"  => query.Where(v => v.ReferenceNo != null && v.ReferenceNo.Contains(criterion.TextValue)),
                    "Subject"      => query.Where(v => v.Subject != null && v.Subject.Contains(criterion.TextValue)),
                    "EmployeeName" => query.Where(v => v.EmployeeName != null && v.EmployeeName.Contains(criterion.TextValue)),
                    "ServiceId"    => query.Where(v => v.ServiceId != null && v.ServiceId.Contains(criterion.TextValue)),
                    "RABID"        => query.Where(v => v.RABID != null && v.RABID.Contains(criterion.TextValue)),
                    "CreatedByName" => query.Where(v => v.CreatedByName != null && v.CreatedByName.Contains(criterion.TextValue)),
                    _ => query
                };
                break;

            case SearchFieldType.ExactId when fieldDef.IsStringId && !string.IsNullOrWhiteSpace(criterion.StringIdValue):
                query = prop switch
                {
                    "RecordType" => query.Where(v => v.RecordType == criterion.StringIdValue),
                    "Status"     => query.Where(v => v.Status == criterion.StringIdValue),
                    _ => query
                };
                break;

            case SearchFieldType.ExactId when !fieldDef.IsStringId && criterion.IdValue.HasValue && criterion.IdValue.Value > 0:
                query = prop switch
                {
                    "UnitId" => query.Where(v => v.UnitId == criterion.IdValue.Value),
                    _ => query
                };
                break;

            case SearchFieldType.DateRange:
                if (criterion.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "RecordDate" => query.Where(v => v.RecordDate >= criterion.DateFrom.Value),
                        "CreatedDate" => query.Where(v => v.CreatedDate >= new DateTimeOffset(criterion.DateFrom.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)),
                        _ => query
                    };
                }
                if (criterion.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "RecordDate" => query.Where(v => v.RecordDate <= criterion.DateTo.Value),
                        "CreatedDate" => query.Where(v => v.CreatedDate <= new DateTimeOffset(criterion.DateTo.Value.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero)),
                        _ => query
                    };
                }
                break;
        }

        return query;
    }
}
