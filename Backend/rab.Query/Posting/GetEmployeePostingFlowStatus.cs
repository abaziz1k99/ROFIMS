using MediatR;
using ViewModels;

namespace Queries.Posting;

public record GetEmployeePostingFlowStatusRequest(List<int> EmployeeIds, string PostingType) : IRequest<List<EmployeePostingFlowStatusDto>>;
