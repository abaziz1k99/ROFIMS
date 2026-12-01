using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.RankEquivalent
{

	public record DeleteRankEquivalent(Int32 EquivalentNameID,Int32 MotherOrgRankId): IRequest<ResultViewModel>;

}
