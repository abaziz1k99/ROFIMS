using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PresentStatusInfo
{

	public record DeletePresentStatusInfo(Int32 PresentStatusID,Int32 EmployeeID): IRequest<ResultViewModel>;

}
