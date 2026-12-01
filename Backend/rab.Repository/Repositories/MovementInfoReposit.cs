
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;
using ViewModels;

namespace Repositories
{
	public class MovementInfoReposit : RepositoryBase<MovementInfo>, IMovementInfo
	{
		public MovementInfoReposit(IServiceProvider provider) : base(provider)
		{
		}

		public async Task<(List<MovementInfo> Items, int TotalCount)> GetPaginatedFilteredAsync(
			MovementInfoFilterRequest filter,
			int pageNo,
			int rowPerPage,
			CancellationToken cancellationToken = default,
			IReadOnlyCollection<int> allowedIssuingUnitIds = null)
		{
			var query = db.Set<MovementInfo>().AsNoTracking().AsQueryable();

			// Access scope: restrict to movements issued by a unit in the caller's
			// scope (CurrentUnitId = source/issuing unit). null = full access (no
			// restriction). The CurrentUnitId != null guard hides unattributed rows
			// (null issuing unit) from scoped users. Applied before Count/paging so
			// totals reflect the scoped set.
			if (allowedIssuingUnitIds != null && allowedIssuingUnitIds.Count > 0)
				query = query.Where(m => m.CurrentUnitId != null
					&& allowedIssuingUnitIds.Contains(m.CurrentUnitId.Value));

			if (filter != null)
			{
				if (!string.IsNullOrWhiteSpace(filter.SearchText))
				{
					var term = filter.SearchText.Trim();
					query = query.Where(m => m.LetterNo != null && EF.Functions.Like(m.LetterNo, $"%{term}%"));
				}

				if (filter.MoveOrderType.HasValue)
					query = query.Where(m => m.MoveOrderType == filter.MoveOrderType.Value);

				// Date range: prefer LetterDate; fall back to CreatedDate (compared as DateOnly).
				if (filter.DateFrom.HasValue)
				{
					var from = filter.DateFrom.Value;
					query = query.Where(m =>
						(m.LetterDate != null && m.LetterDate.Value >= from) ||
						(m.LetterDate == null && DateOnly.FromDateTime(m.CreatedDate.UtcDateTime) >= from));
				}

				if (filter.DateTo.HasValue)
				{
					var to = filter.DateTo.Value;
					query = query.Where(m =>
						(m.LetterDate != null && m.LetterDate.Value <= to) ||
						(m.LetterDate == null && DateOnly.FromDateTime(m.CreatedDate.UtcDateTime) <= to));
				}
			}

			var ordered = query
				.OrderByDescending(m => m.LetterDate)
				.ThenByDescending(m => m.CreatedDate);

			var totalCount = await ordered.CountAsync(cancellationToken);
			if (totalCount == 0)
				return (new List<MovementInfo>(), 0);

			var page = Math.Max(1, pageNo);
			var take = Math.Max(1, Math.Min(100, rowPerPage));
			var items = await ordered
				.Skip((page - 1) * take)
				.Take(take)
				.ToListAsync(cancellationToken);

			return (items, totalCount);
		}
	}
}
