using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetPostingOrderMastersRequest : IRequest<List<PostingOrderMasterDto>>;
