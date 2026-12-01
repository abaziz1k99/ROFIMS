using MediatR;
using rab.Models;

namespace Queries.PostingReceive;

public record GetApprovedPostingOrdersRequest() : IRequest<List<VwPostingReceiveWithEmployees>>;
