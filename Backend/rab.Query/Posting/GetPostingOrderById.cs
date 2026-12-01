using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetPostingOrderByIdRequest(int Id) : IRequest<PostingOrderMasterWithDetailsDto>;
