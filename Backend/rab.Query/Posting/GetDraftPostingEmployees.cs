using MediatR;
using rab.Models;

namespace Queries.Posting;

public record GetDraftPostingEmployeesRequest(int DraftPostingMasterId) : IRequest<List<VwDraftPostingWithEmployees>>;
