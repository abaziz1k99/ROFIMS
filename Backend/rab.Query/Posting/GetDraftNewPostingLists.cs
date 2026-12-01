using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftNewPostingListsRequest : IRequest<List<DraftPostingListDto>>;
