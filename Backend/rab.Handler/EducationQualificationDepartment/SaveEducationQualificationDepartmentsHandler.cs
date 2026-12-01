using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.EducationQualificationDepartment;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.EducationQualificationDepartment
{
    public class SaveEducationQualificationDepartmentsHandler
        : IRequestHandler<SaveEducationQualificationDepartments, ResultViewModel>
    {
        private readonly IEducationQualificationDepartment _repo;

        public SaveEducationQualificationDepartmentsHandler(IEducationQualificationDepartment repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SaveEducationQualificationDepartments request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            var now = DateTimeOffset.Now;
            var user = string.IsNullOrWhiteSpace(dto.CreatedBy) ? "system" : dto.CreatedBy;

            var rows = (dto.DepartmentCodeIds ?? new List<int>())
                .Distinct()
                .Select(deptId => new rab.Models.EducationQualificationDepartment
                {
                    QualificationCodeId = dto.QualificationCodeId,
                    DepartmentCodeId = deptId,
                    OrgId = dto.OrgId,
                    Status = dto.Status,
                    CreatedBy = user,
                    CreatedDate = now,
                    LastUpdatedBy = string.IsNullOrWhiteSpace(dto.LastUpdatedBy) ? user : dto.LastUpdatedBy,
                    Lastupdate = now
                })
                .ToList();

            return await _repo.ReplaceForQualificationAsync(dto.QualificationCodeId, rows);
        }
    }
}
