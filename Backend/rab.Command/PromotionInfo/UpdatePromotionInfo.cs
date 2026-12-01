using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PromotionInfo
{

	public record UpdatePromotionInfo(rab.Models.PromotionInfo Model): IRequest<ResultViewModel>;

}
