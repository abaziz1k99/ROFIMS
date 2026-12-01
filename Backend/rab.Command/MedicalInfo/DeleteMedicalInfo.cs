using System;
using rab.Models;
using ViewModels;
using System.Linq.Expressions;
using MediatR;

namespace Commands.MedicalInfo
{

	public record DeleteMedicalInfo(Int32 MedicalInfoId,Int32 EmployeeId): IRequest<ResultViewModel>;

}
