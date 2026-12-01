using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftNewPostingMastersRequest : IRequest<List<DraftPostingMasterDto>>;
