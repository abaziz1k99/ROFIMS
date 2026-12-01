using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MOServHistory
{

	public record InsertMOServHistory(rab.Models.MOServHistory Model): IRequest<ResultViewModel>;

}
