using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MedicalInfo
{

	public record InsertMedicalInfo(rab.Models.MedicalInfo Model): IRequest<ResultViewModel>;

}
