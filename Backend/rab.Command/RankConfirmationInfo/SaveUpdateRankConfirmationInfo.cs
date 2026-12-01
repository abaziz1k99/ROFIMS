using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankConfirmationInfo
{

	public record SaveUpdateRankConfirmationInfo(Expression<Func<rab.Models.RankConfirmationInfo,bool>>expression,rab.Models.RankConfirmationInfo Model): IRequest<ResultViewModel>;

}
