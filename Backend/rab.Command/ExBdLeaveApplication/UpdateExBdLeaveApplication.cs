using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ExBdLeaveApplication
{

	public record UpdateExBdLeaveApplication(rab.Models.ExBdLeaveApplication Model): IRequest<ResultViewModel>;

}
