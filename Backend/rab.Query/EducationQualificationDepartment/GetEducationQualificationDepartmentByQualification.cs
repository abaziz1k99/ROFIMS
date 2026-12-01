using MediatR;
using System.Linq;

namespace Queries.EducationQualificationDepartment
{
    public record GetEducationQualificationDepartmentByQualification(int QualificationCodeId)
        : IRequest<IQueryable<rab.Models.EducationQualificationDepartment>>;
}
