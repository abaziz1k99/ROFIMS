using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PromotionInfo
{

	public record DeletePromotionInfo(Int32 EmployeeID,Int32 PromotionID): IRequest<ResultViewModel>;

}
