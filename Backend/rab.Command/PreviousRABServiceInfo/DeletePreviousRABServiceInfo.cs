using System;
using ViewModels;
using MediatR;

namespace Commands.PreviousRABServiceInfo
{
    public record DeletePreviousRABServiceInfo(Int32 EmployeeID, Int32 PreviousRABServiceID) : IRequest<ResultViewModel>;
}
