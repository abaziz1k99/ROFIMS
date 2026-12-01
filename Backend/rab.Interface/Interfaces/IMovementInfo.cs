
using rab.Models;
using ViewModels;


namespace Interfaces
{
	public interface IMovementInfo : IRepositoryBase<MovementInfo>
	{
		Task<(List<MovementInfo> Items, int TotalCount)> GetPaginatedFilteredAsync(
			MovementInfoFilterRequest filter,
			int pageNo,
			int rowPerPage,
			CancellationToken cancellationToken = default,
			IReadOnlyCollection<int> allowedIssuingUnitIds = null);
	}
}
