using System;
using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveApplication
{
    public record AvailExBdLeave(
        int ExBdLeaveApplicationId,
        string AvailStatus,
        DateOnly? AvailStartDate,
        DateOnly? AvailEndDate,
        string Remarks,
        string CurrentUser
    ) : IRequest<ResultViewModel>;
}
