using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CommonCode
{

	public record InsertCommonCode(rab.Models.CommonCode Model): IRequest<ResultViewModel>;

}
