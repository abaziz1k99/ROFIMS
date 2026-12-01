using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.PresentStatusInfo
{

	public record UpdatePresentStatusInfo(rab.Models.PresentStatusInfo Model): IRequest<ResultViewModel>;

}
