using ViewModels;

namespace Interfaces;

public interface IServingMemberFilterOptionsQuery
{
    Task<ServingMemberFilterOptions> GetFilterOptionsAsync(CancellationToken cancellationToken = default);
}
