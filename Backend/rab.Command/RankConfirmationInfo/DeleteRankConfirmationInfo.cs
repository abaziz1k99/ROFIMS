using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankConfirmationInfo
{

	public record DeleteRankConfirmationInfo(Int32 EmployeeId,Int32 RankConfirmId): IRequest<ResultViewModel>;

}
