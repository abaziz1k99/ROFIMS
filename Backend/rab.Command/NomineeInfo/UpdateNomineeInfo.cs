using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.NomineeInfo
{

	public record UpdateNomineeInfo(rab.Models.NomineeInfo Model): IRequest<ResultViewModel>;

}
