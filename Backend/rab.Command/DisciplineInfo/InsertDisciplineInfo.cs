using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.DisciplineInfo
{

	public record InsertDisciplineInfo(rab.Models.DisciplineInfo Model): IRequest<ResultViewModel>;

}
