using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetServingMemberFilterOptions() : IRequest<ServingMemberFilterOptions>;
