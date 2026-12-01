using System.Threading;
using System.Threading.Tasks;
using Commands.IdentityUserMapping;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.IdentityUserMapping
{
    public class ClearIdentityUserMappingHandler : IRequestHandler<ClearIdentityUserMapping, ResultViewModel>
    {
        private readonly IIdentityUserMapping _repo;

        public ClearIdentityUserMappingHandler(IIdentityUserMapping repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(ClearIdentityUserMapping request, CancellationToken cancellationToken)
        {
            var result = await _repo.DeleteAsync(m => m.IdentityUserId == request.IdentityUserId);
            if (result.StatusCode == 0)
            {
                result.StatusCode = 200;
                result.Description = "No mapping found.";
            }
            return result;
        }
    }
}
