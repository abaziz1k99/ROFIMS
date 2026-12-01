using MediatR;
using System.Linq.Expressions;namespace Queries.MedicalInfo
{

	public record GetMedicalInfoOnKeys(Int32 MedicalInfoId,Int32 EmployeeId): IRequest<IQueryable<rab.Models.MedicalInfo>>;

}
