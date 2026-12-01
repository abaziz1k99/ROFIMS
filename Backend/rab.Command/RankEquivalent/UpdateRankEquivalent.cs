using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankEquivalent
{

	public record UpdateRankEquivalent(rab.Models.RankEquivalent Model): IRequest<ResultViewModel>;

}
