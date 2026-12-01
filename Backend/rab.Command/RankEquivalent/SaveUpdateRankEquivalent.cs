using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankEquivalent
{

	public record SaveUpdateRankEquivalent(Expression<Func<rab.Models.RankEquivalent,bool>>expression,rab.Models.RankEquivalent Model): IRequest<ResultViewModel>;

}
