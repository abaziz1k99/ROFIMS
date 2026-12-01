using MediatR;
using ViewModels;

namespace Commands.EmployeeInfo;

public record AllocateRabIdCommand(List<int> EmployeeIds) : IRequest<List<AllocateRabIdResultItem>>;
