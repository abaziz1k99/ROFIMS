using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftInterPostingMastersRequest : IRequest<List<DraftInterPostingMasterDto>>;
