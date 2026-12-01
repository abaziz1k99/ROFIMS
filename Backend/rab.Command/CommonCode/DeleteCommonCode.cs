using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.CommonCode
{

	public record DeleteCommonCode(Int32 CodeId): IRequest<ResultViewModel>;

}
