using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PromotionInfo
{

	public record SaveUpdatePromotionInfo(Expression<Func<rab.Models.PromotionInfo,bool>>expression,rab.Models.PromotionInfo Model): IRequest<ResultViewModel>;

}
