using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.EmployeeInfo
{
    public record UpdatePostingStatus(List<int> EmployeeIds, string PostingStatus) : IRequest<ResultViewModel>;
}
