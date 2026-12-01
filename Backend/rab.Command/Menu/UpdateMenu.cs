using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Menu
{

	public record UpdateMenu(rab.Models.Menu Model): IRequest<ResultViewModel>;

}
