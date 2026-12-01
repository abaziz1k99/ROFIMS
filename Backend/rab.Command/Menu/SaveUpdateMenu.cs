using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Menu
{

	public record SaveUpdateMenu(Expression<Func<rab.Models.Menu,bool>>expression,rab.Models.Menu Model): IRequest<ResultViewModel>;

}
