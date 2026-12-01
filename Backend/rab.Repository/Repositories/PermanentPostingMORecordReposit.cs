using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;
using ViewModels;

namespace Repositories
{
    public class PermanentPostingMORecordReposit : RepositoryBase<PermanentPostingMORecord>, IPermanentPostingMORecord
    {
        public PermanentPostingMORecordReposit(IServiceProvider provider) : base(provider) { }

        /// <param name="allowedMemberTypeIds">
        /// Caller's member-type access. null = unrestricted. A row whose posted-out
        /// employee has no member type is excluded when scoped — same rule the
        /// serving-members list uses.
        /// </param>
        public async Task<List<PermanentPostingMORecordDto>> GetAllWithEmployeeAsync(List<int> allowedMemberTypeIds = null)
        {
            var source = db.VwPermanentPostingMORecordList.AsNoTracking().AsQueryable();
            if (allowedMemberTypeIds is { Count: > 0 })
                source = source.Where(v => v.PostedOutMemberType != null
                                        && allowedMemberTypeIds.Contains(v.PostedOutMemberType.Value));

            return await (
                from v in source
                orderby v.Id descending
                select new PermanentPostingMORecordDto
                {
                    Id = v.Id,
                    RecordNo = v.RecordNo,
                    PostedOutEmployeeId = v.PostedOutEmployeeId,
                    PostingUnitId = v.PostingUnitId,
                    PostingOrderNo = v.PostingOrderNo,
                    PostingOrderDate = v.PostingOrderDate,
                    PossibleReleaseDate = v.PossibleReleaseDate,
                    IsReliever = v.IsReliever,
                    RelieverNotGivenReason = v.RelieverNotGivenReason,
                    IsTransferWithoutReliever = v.IsTransferWithoutReliever,
                    RelieverEmployeeId = v.RelieverEmployeeId,
                    NoteSheetClearance = v.NoteSheetClearance,
                    NSClearanceDate = v.NSClearanceDate,
                    ClearanceGiven = v.ClearanceGiven,
                    ClearanceGivenDate = v.ClearanceGivenDate,
                    OrderFormat = v.OrderFormat,
                    PostingOrderFilesReferences = v.PostingOrderFilesReferences,
                    Status = v.Status,
                    CreatedBy = v.CreatedBy,
                    CreatedDate = v.CreatedDate,
                    LastUpdatedBy = v.LastUpdatedBy,
                    Lastupdate = v.Lastupdate,
                    ServiceId = v.PostedOutServiceId,
                    PostedOutName = v.PostedOutName,
                    PostedOutRabId = v.PostedOutRabId,
                    PostedOutPrefix = v.PostedOutPrefix,
                    PostedOutRank = v.PostedOutRank,
                    PostedOutCorps = v.PostedOutCorps,
                    PostedOutTrade = v.PostedOutTrade,
                    PostingUnitName = v.PostingUnitName,
                    PostedOutRabUnitId = v.PostedOutRabUnitId,
                    PostedOutRabUnit = v.PostedOutRabUnit,
                    PostedOutRabUnitBN = v.PostedOutRabUnitBN,
                    RelieverServiceId = v.RelieverServiceId,
                    RelieverPrefix = v.RelieverPrefix,
                    PostedOutNameBN = v.PostedOutNameBN,
                    PostedOutPrefixBN = v.PostedOutPrefixBN,
                    PostedOutRankBN = v.PostedOutRankBN,
                    PostedOutCorpsBN = v.PostedOutCorpsBN,
                    PostedOutTradeBN = v.PostedOutTradeBN,
                    PostingUnitNameBN = v.PostingUnitNameBN,
                    RelieverPrefixBN = v.RelieverPrefixBN
                }
            ).ToListAsync();
        }

        public async Task<(List<PermanentPostingMORecordDto> Items, int TotalCount)> GetAllWithEmployeePaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null)
        {
            var query = db.VwPermanentPostingMORecordList.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(v =>
                    (v.PostedOutName != null && v.PostedOutName.Contains(s)) ||
                    (v.PostedOutServiceId != null && v.PostedOutServiceId.Contains(s)) ||
                    (v.PostedOutRabId != null && v.PostedOutRabId.Contains(s)) ||
                    (v.PostingUnitName != null && v.PostingUnitName.Contains(s)) ||
                    (v.RelieverServiceId != null && v.RelieverServiceId.Contains(s)));
            }

            if (dateFrom.HasValue)
                query = query.Where(v => v.PostingOrderDate >= dateFrom.Value);
            if (dateTo.HasValue)
                query = query.Where(v => v.PostingOrderDate <= dateTo.Value);

            var totalCount = await query.CountAsync();
            if (totalCount == 0)
                return (new List<PermanentPostingMORecordDto>(), 0);

            var pg = pagination ?? new Pagination();
            var pageNo = Math.Max(1, pg.page_no);
            var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));

            var items = await query
                .OrderByDescending(v => v.Id)
                .Skip((pageNo - 1) * rowPerPage)
                .Take(rowPerPage)
                .Select(v => new PermanentPostingMORecordDto
                {
                    Id = v.Id,
                    RecordNo = v.RecordNo,
                    PostedOutEmployeeId = v.PostedOutEmployeeId,
                    PostingUnitId = v.PostingUnitId,
                    PostingOrderNo = v.PostingOrderNo,
                    PostingOrderDate = v.PostingOrderDate,
                    PossibleReleaseDate = v.PossibleReleaseDate,
                    IsReliever = v.IsReliever,
                    RelieverNotGivenReason = v.RelieverNotGivenReason,
                    IsTransferWithoutReliever = v.IsTransferWithoutReliever,
                    RelieverEmployeeId = v.RelieverEmployeeId,
                    NoteSheetClearance = v.NoteSheetClearance,
                    NSClearanceDate = v.NSClearanceDate,
                    ClearanceGiven = v.ClearanceGiven,
                    ClearanceGivenDate = v.ClearanceGivenDate,
                    OrderFormat = v.OrderFormat,
                    PostingOrderFilesReferences = v.PostingOrderFilesReferences,
                    Status = v.Status,
                    CreatedBy = v.CreatedBy,
                    CreatedDate = v.CreatedDate,
                    LastUpdatedBy = v.LastUpdatedBy,
                    Lastupdate = v.Lastupdate,
                    ServiceId = v.PostedOutServiceId,
                    PostedOutName = v.PostedOutName,
                    PostedOutRabId = v.PostedOutRabId,
                    PostedOutPrefix = v.PostedOutPrefix,
                    PostedOutRank = v.PostedOutRank,
                    PostedOutCorps = v.PostedOutCorps,
                    PostedOutTrade = v.PostedOutTrade,
                    PostingUnitName = v.PostingUnitName,
                    PostedOutRabUnitId = v.PostedOutRabUnitId,
                    PostedOutRabUnit = v.PostedOutRabUnit,
                    PostedOutRabUnitBN = v.PostedOutRabUnitBN,
                    RelieverServiceId = v.RelieverServiceId,
                    RelieverPrefix = v.RelieverPrefix,
                    PostedOutNameBN = v.PostedOutNameBN,
                    PostedOutPrefixBN = v.PostedOutPrefixBN,
                    PostedOutRankBN = v.PostedOutRankBN,
                    PostedOutCorpsBN = v.PostedOutCorpsBN,
                    PostedOutTradeBN = v.PostedOutTradeBN,
                    PostingUnitNameBN = v.PostingUnitNameBN,
                    RelieverPrefixBN = v.RelieverPrefixBN
                })
                .ToListAsync();

            return (items, totalCount);
        }

        /// <summary>
        /// Dashboard "Posted Out" KPI. A record with no PostingUnitId is a half-entered
        /// row — the member has not actually been posted out anywhere — so it is not
        /// counted. NOTE: GetAllWithEmployeePaginatedAsync above deliberately does NOT
        /// apply this filter; it currently has no caller, so it was left as-is rather
        /// than changed on a guess. Count and page therefore disagree by design.
        /// </summary>
        public async Task<int> GetAllWithEmployeeCountAsync(
            string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null)
        {
            var query = db.VwPermanentPostingMORecordList.AsNoTracking()
                .Where(v => v.PostingUnitId != null);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(v =>
                    (v.PostedOutName != null && v.PostedOutName.Contains(s)) ||
                    (v.PostedOutServiceId != null && v.PostedOutServiceId.Contains(s)) ||
                    (v.PostedOutRabId != null && v.PostedOutRabId.Contains(s)) ||
                    (v.PostingUnitName != null && v.PostingUnitName.Contains(s)) ||
                    (v.RelieverServiceId != null && v.RelieverServiceId.Contains(s)));
            }

            if (dateFrom.HasValue)
                query = query.Where(v => v.PostingOrderDate >= dateFrom.Value);
            if (dateTo.HasValue)
                query = query.Where(v => v.PostingOrderDate <= dateTo.Value);

            // Count only — no ordering, paging or projection.
            return await query.CountAsync();
        }

        /// <param name="allowedMemberTypeIds">
        /// Caller's member-type access. null = unrestricted. Scoping is on the POSTED-OUT
        /// member — the RAB member each row is about — not on the incoming reliever.
        /// </param>
        public async Task<(List<PermanentPostingCombinedReportDto> Items, int TotalCount)> GetCombinedReportPaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, bool? entryStatus = null,
            List<int> allowedMemberTypeIds = null, int? rabUnitId = null)
        {
            // Posted-out records with no reliever assigned (IsReliever = 0 / NULL) carry no
            // reliever side at all, so they are excluded from this combined report.
            var query = db.VwPermanentPostingCombinedReport.AsNoTracking()
                .Where(v => v.IsReliever == true);

            if (allowedMemberTypeIds is { Count: > 0 })
                query = query.Where(v => v.PostedOutMemberType != null
                                      && allowedMemberTypeIds.Contains(v.PostedOutMemberType.Value));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(v =>
                    (v.PostedOutName != null && v.PostedOutName.Contains(s)) ||
                    (v.PostedOutServiceId != null && v.PostedOutServiceId.Contains(s)) ||
                    (v.RelieverServiceId != null && v.RelieverServiceId.Contains(s)) ||
                    (v.RelieverNameBangla != null && v.RelieverNameBangla.Contains(s)) ||
                    (v.MotherOrgName != null && v.MotherOrgName.Contains(s)) ||
                    (v.MotherOrgUnitName != null && v.MotherOrgUnitName.Contains(s)));
            }

            if (dateFrom.HasValue)
                query = query.Where(v => v.PostingOrderDate >= dateFrom.Value);
            if (dateTo.HasValue)
                query = query.Where(v => v.PostingOrderDate <= dateTo.Value);
            if (entryStatus.HasValue)
                query = query.Where(v => v.IsAddedInNewJoineeDataEntry == entryStatus.Value);
            // Present battalion of the posted-out member.
            if (rabUnitId.HasValue)
                query = query.Where(v => v.PostedOutRabUnitId == rabUnitId.Value);

            var totalCount = await query.CountAsync();
            if (totalCount == 0)
                return (new List<PermanentPostingCombinedReportDto>(), 0);

            var pg = pagination ?? new Pagination();
            var pageNo = Math.Max(1, pg.page_no);
            var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));

            var items = await query
                .OrderByDescending(v => v.Id)
                .Skip((pageNo - 1) * rowPerPage)
                .Take(rowPerPage)
                .Select(v => new PermanentPostingCombinedReportDto
                {
                    Id = v.Id,
                    PostingOrderNo = v.PostingOrderNo,
                    PostingOrderDate = v.PostingOrderDate,
                    PossibleReleaseDate = v.PossibleReleaseDate,
                    IsReliever = v.IsReliever,
                    PostedOutName = v.PostedOutName,
                    PostedOutServiceId = v.PostedOutServiceId,
                    PostedOutPrefix = v.PostedOutPrefix,
                    PostedOutNameBN = v.PostedOutNameBN,
                    PostedOutPrefixBN = v.PostedOutPrefixBN,
                    PostedOutRabUnitId = v.PostedOutRabUnitId,
                    PostedOutRabUnit = v.PostedOutRabUnit,
                    PostedOutRabUnitBN = v.PostedOutRabUnitBN,
                    JoineeDetailId = v.JoineeDetailId,
                    IsAddedInNewJoineeDataEntry = v.IsAddedInNewJoineeDataEntry,
                    RelieverServiceId = v.RelieverServiceId,
                    RelieverNameBangla = v.RelieverNameBangla,
                    RelieverPrefix = v.RelieverPrefix,
                    RelieverPrefixBN = v.RelieverPrefixBN,
                    MotherOrgName = v.MotherOrgName,
                    MotherOrgNameBN = v.MotherOrgNameBN,
                    MotherOrgUnitName = v.MotherOrgUnitName,
                    MotherOrgUnitNameBN = v.MotherOrgUnitNameBN,
                    MemberTypeName = v.MemberTypeName,
                    MemberTypeNameBN = v.MemberTypeNameBN,
                    RankName = v.RankName,
                    RankNameBN = v.RankNameBN,
                    CorpsName = v.CorpsName,
                    CorpsNameBN = v.CorpsNameBN,
                    TradeName = v.TradeName,
                    TradeNameBN = v.TradeNameBN,
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(List<PostedOutServedReportDto> Items, int TotalCount)> GetPostedOutServedReportPaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null,
            int? rankId = null, int? presentUnitId = null)
        {
            // Only members with a posted-out record not yet finally posted out (IsFinalPostedOut = 0).
            var query = db.VwPostedOutServedReport.AsNoTracking()
                .Where(v => v.IsFinalPostedOut == false);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(v =>
                    (v.Name != null && v.Name.Contains(s)) ||
                    (v.NameBN != null && v.NameBN.Contains(s)) ||
                    (v.ServiceId != null && v.ServiceId.Contains(s)) ||
                    (v.Rank != null && v.Rank.Contains(s)) ||
                    (v.PresentUnit != null && v.PresentUnit.Contains(s)) ||
                    (v.PostedUnit != null && v.PostedUnit.Contains(s)) ||
                    (v.ContactNumber != null && v.ContactNumber.Contains(s)));
            }

            if (dateFrom.HasValue)
                query = query.Where(v => v.ServedFromDate >= dateFrom.Value);
            if (dateTo.HasValue)
                query = query.Where(v => v.ServedFromDate <= dateTo.Value);
            if (rankId.HasValue)
                query = query.Where(v => v.RankId == rankId.Value);
            if (presentUnitId.HasValue)
                query = query.Where(v => v.PresentUnitId == presentUnitId.Value);

            var totalCount = await query.CountAsync();
            if (totalCount == 0)
                return (new List<PostedOutServedReportDto>(), 0);

            var pg = pagination ?? new Pagination();
            var pageNo = Math.Max(1, pg.page_no);
            var rowPerPage = Math.Max(1, Math.Min(100, (int)pg.row_per_page));

            // Canonical order: Mother Org → Rank → Corps → Trade, then served date.
            var items = await query
                .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
                .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
                .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
                .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
                .ThenBy(v => v.ServedFromDate)
                .ThenBy(v => v.EmployeeID)
                .Skip((pageNo - 1) * rowPerPage)
                .Take(rowPerPage)
                .Select(v => new PostedOutServedReportDto
                {
                    EmployeeID = v.EmployeeID,
                    ServiceId = v.ServiceId,
                    Prefix = v.Prefix,
                    PrefixBN = v.PrefixBN,
                    Rank = v.Rank,
                    RankBN = v.RankBN,
                    Corps = v.Corps,
                    CorpsBN = v.CorpsBN,
                    Trade = v.Trade,
                    TradeBN = v.TradeBN,
                    Name = v.Name,
                    NameBN = v.NameBN,
                    ServedFromDate = v.ServedFromDate,
                    PresentUnit = v.PresentUnit,
                    PresentUnitBN = v.PresentUnitBN,
                    PostedUnit = v.PostedUnit,
                    PostedUnitBN = v.PostedUnitBN,
                    ContactNumber = v.ContactNumber,
                    PostingOrderDate = v.PostingOrderDate,
                    IsFinalPostedOut = v.IsFinalPostedOut,
                    Rmks = v.Rmks
                })
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
