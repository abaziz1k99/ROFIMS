using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftNewPostingByIdRequest(int Id) : IRequest<DraftPostingMasterWithDetailsDto>;
