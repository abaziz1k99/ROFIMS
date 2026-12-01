using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.DisciplineInfo
{

	public record UpdateDisciplineInfo(rab.Models.DisciplineInfo Model): IRequest<ResultViewModel>;

}
