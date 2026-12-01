using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PersonalInfo
{

	public record UpdatePersonalInfo(rab.Models.PersonalInfo Model): IRequest<ResultViewModel>;

}
