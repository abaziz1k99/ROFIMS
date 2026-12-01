using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MOServHistory
{

	public record DeleteMOServHistory(Int32 ServHisID): IRequest<ResultViewModel>;

}
