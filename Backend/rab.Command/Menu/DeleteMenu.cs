using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.Menu
{

	public record DeleteMenu(Int32 Id): IRequest<ResultViewModel>;

}
