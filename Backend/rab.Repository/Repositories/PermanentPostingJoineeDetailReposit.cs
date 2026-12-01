using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;
using ViewModels;

namespace Repositories
{
    public class PermanentPostingJoineeDetailReposit : RepositoryBase<PermanentPostingJoineeDetail>, IPermanentPostingJoineeDetail
    {
        public PermanentPostingJoineeDetailReposit(IServiceProvider provider) : base(provider) { }

        /// <param name="allowedMemberTypeIds">
        /// Caller's member-type access. null = unrestricted. Scoping is on the joinee's
        /// own MemberType; a joinee saved without one is excluded when scoped — same
        /// rule the serving-members list uses.
        /// </param>
        public async Task<List<PermanentPostingJoineeDetailListDto>> GetAllListAsync(List<int> allowedMemberTypeIds = null)
        {
            var source = db.VwPermanentPostingJoineeDetailList.AsNoTracking().AsQueryable();
            if (allowedMemberTypeIds is { Count: > 0 })
                source = source.Where(v => v.MemberType != null
                                        && allowedMemberTypeIds.Contains(v.MemberType.Value));

            return await (
                from v in source
                orderby v.Id descending
                select MapToDto(v)
            ).ToListAsync();
        }

        public async Task<(List<PermanentPostingJoineeDetailListDto> Items, int TotalCount)> GetPaginatedFilteredAsync(
            PermanentPostingJoineeDetailFilterRequest filter, int pageNo, int rowPerPage, CancellationToken cancellationToken = default)
        {
            var query = db.VwPermanentPostingJoineeDetailList.AsNoTracking().AsQueryable();

            query = ApplyFilter(query, filter);

            var ordered = query.OrderByDescending(v => v.Id);
            var totalCount = await ordered.CountAsync(cancellationToken);

            if (totalCount == 0)
                return (new List<PermanentPostingJoineeDetailListDto>(), 0);

            var page = Math.Max(1, pageNo);
            var take = Math.Max(1, Math.Min(100, rowPerPage));
            var items = await ordered
                .Skip((page - 1) * take)
                .Take(take)
                .Select(v => MapToDto(v))
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<int> GetCountFilteredAsync(
            PermanentPostingJoineeDetailFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var query = db.VwPermanentPostingJoineeDetailList.AsNoTracking().AsQueryable();

            query = ApplyFilter(query, filter);

            // Count only — no ordering, paging or projection.
            return await query.CountAsync(cancellationToken);
        }

        /// <summary>
        /// Shared predicate builder for the paginated-list and count endpoints so both
        /// always see the same rows. Instance (not static) — the RAB rank tier filter
        /// needs <c>db</c> to EXISTS against RankEquivalent.
        /// </summary>
        private IQueryable<VwPermanentPostingJoineeDetailList> ApplyFilter(
            IQueryable<VwPermanentPostingJoineeDetailList> query, PermanentPostingJoineeDetailFilterRequest filter)
        {
            if (filter == null) return query;

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                var term = filter.SearchText.Trim();
                query = query.Where(v =>
                    (v.ServiceId != null && EF.Functions.Like(v.ServiceId, $"%{term}%")) ||
                    (v.NameBangla != null && EF.Functions.Like(v.NameBangla, $"%{term}%")) ||
                    (v.JoiningOrderNo != null && EF.Functions.Like(v.JoiningOrderNo, $"%{term}%")) ||
                    (v.MotherOrgName != null && EF.Functions.Like(v.MotherOrgName, $"%{term}%")) ||
                    (v.MotherOrgUnitName != null && EF.Functions.Like(v.MotherOrgUnitName, $"%{term}%")));
            }

            if (filter.IsAddedInNewJoineeDataEntry.HasValue)
                query = query.Where(v => v.IsAddedInNewJoineeDataEntry == filter.IsAddedInNewJoineeDataEntry.Value);

            if (filter.DateFrom.HasValue)
                query = query.Where(v => v.JoiningOrderDate != null && v.JoiningOrderDate >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(v => v.JoiningOrderDate != null && v.JoiningOrderDate <= filter.DateTo.Value);

            if (filter.PossibleJoiningDateFrom.HasValue)
                query = query.Where(v => v.PossibleJoiningDate != null && v.PossibleJoiningDate >= filter.PossibleJoiningDateFrom.Value);

            if (filter.PossibleJoiningDateTo.HasValue)
                query = query.Where(v => v.PossibleJoiningDate != null && v.PossibleJoiningDate <= filter.PossibleJoiningDateTo.Value);

            // Member attribute filters — the joinee's own Mother Org / Member Type /
            // Rank / Corps / Trade, as captured on the Permanent Posting MO Record.
            if (filter.MotherOrgIds is { Count: > 0 })
            {
                var orgIds = filter.MotherOrgIds;
                query = query.Where(v => v.MotherOrgId != null && orgIds.Contains(v.MotherOrgId.Value));
            }

            if (filter.MemberTypeIds is { Count: > 0 })
            {
                var memberTypeIds = filter.MemberTypeIds;
                query = query.Where(v => v.MemberType != null && memberTypeIds.Contains(v.MemberType.Value));
            }

            if (filter.RankId is > 0)
                query = query.Where(v => v.Rank == filter.RankId.Value);

            // "Joinee's Mother Org Rank is equivalent to the picked RAB rank tier" —
            // EXISTS against RankEquivalent, same mapping the dynamic reports use.
            if (filter.RabRankEquivalentId is > 0)
            {
                var tierId = filter.RabRankEquivalentId.Value;
                query = query.Where(v => v.Rank != null
                    && db.RankEquivalent.Any(r => r.EquivalentNameID == tierId && r.MotherOrgRankId == v.Rank.Value));
            }

            if (filter.CorpsIds is { Count: > 0 })
            {
                var corpsIds = filter.CorpsIds;
                query = query.Where(v => v.Corps != null && corpsIds.Contains(v.Corps.Value));
            }

            if (filter.TradeIds is { Count: > 0 })
            {
                var tradeIds = filter.TradeIds;
                query = query.Where(v => v.Trade != null && tradeIds.Contains(v.Trade.Value));
            }

            return query;
        }

        private static PermanentPostingJoineeDetailListDto MapToDto(VwPermanentPostingJoineeDetailList v) => new()
        {
            Id = v.Id,
            PermanentPostingMORecordId = v.PermanentPostingMORecordId,
            IsAddedInNewJoineeDataEntry = v.IsAddedInNewJoineeDataEntry,
            EmployeeId = v.EmployeeId,
            ServiceId = v.ServiceId,
            PreviousRabId = v.PreviousRabId,
            NameBangla = v.NameBangla,
            JoiningOrderNo = v.JoiningOrderNo,
            JoiningOrderDate = v.JoiningOrderDate,
            PossibleJoiningDate = v.PossibleJoiningDate,
            JoiningOrderFilesReferences = v.JoiningOrderFilesReferences,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            LastUpdatedBy = v.LastUpdatedBy,
            Lastupdate = v.Lastupdate,
            LinkStatus = v.LinkStatus,
            ParentRecordNo = v.ParentRecordNo,
            PostedOutEmployeeId = v.PostedOutEmployeeId,
            PostedOutServiceId = v.PostedOutServiceId,
            PostedOutNameBN = v.PostedOutNameBN,
            PostedOutNameEN = v.PostedOutNameEN,
            PostedOutRank = v.PostedOutRank,
            PostedOutRankBN = v.PostedOutRankBN,
            PostedOutRabUnit = v.PostedOutRabUnit,
            PostedOutRabUnitBN = v.PostedOutRabUnitBN,
            MotherOrgName = v.MotherOrgName,
            MotherOrgNameBN = v.MotherOrgNameBN,
            MotherOrgUnitName = v.MotherOrgUnitName,
            MotherOrgUnitNameBN = v.MotherOrgUnitNameBN,
            MemberTypeName = v.MemberTypeName,
            MemberTypeNameBN = v.MemberTypeNameBN,
            PrefixName = v.PrefixName,
            PrefixNameBN = v.PrefixNameBN,
            RankName = v.RankName,
            RankNameBN = v.RankNameBN,
            CorpsName = v.CorpsName,
            CorpsNameBN = v.CorpsNameBN,
            TradeName = v.TradeName,
            TradeNameBN = v.TradeNameBN
        };
    }
}
