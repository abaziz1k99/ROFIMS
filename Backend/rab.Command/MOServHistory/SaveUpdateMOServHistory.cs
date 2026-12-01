using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MOServHistory
{

	public record SaveUpdateMOServHistory(Expression<Func<rab.Models.MOServHistory,bool>>expression,rab.Models.MOServHistory Model): IRequest<ResultViewModel>;

}
