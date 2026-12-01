using MediatR;
using ViewModels;

namespace Commands.EducationQualificationDepartment
{
    public record SaveEducationQualificationDepartments(EducationQualificationDepartmentSaveDto Dto)
        : IRequest<ResultViewModel>;
}
