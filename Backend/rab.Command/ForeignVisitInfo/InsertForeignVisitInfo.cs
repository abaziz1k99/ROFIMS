using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.ForeignVisitInfo
{

	public record InsertForeignVisitInfo(rab.Models.ForeignVisitInfo Model): IRequest<ResultViewModel>;

}
