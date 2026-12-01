using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MOServHistory
{

	public record UpdateMOServHistory(rab.Models.MOServHistory Model): IRequest<ResultViewModel>;

}
