using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetDraftInterPostingByIdRequest(int Id) : IRequest<DraftInterPostingMasterWithDetailsDto>;
