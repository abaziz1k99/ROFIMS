using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.MovementInfo;

public record GetMovementInfoByEmployeeId(int EmployeeId)
    : IRequest<List<MovementInfoByEmployeeDto>>;
