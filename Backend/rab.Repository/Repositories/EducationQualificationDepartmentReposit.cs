using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;
using ViewModels;

namespace Repositories
{
    public class EducationQualificationDepartmentReposit : RepositoryBase<EducationQualificationDepartment>, IEducationQualificationDepartment
    {
        private readonly Entity db;

        public EducationQualificationDepartmentReposit(IServiceProvider provider, Entity dbContext) : base(provider)
        {
            db = dbContext;
        }

        public async Task<ResultViewModel> ReplaceForQualificationAsync(int qualificationCodeId, List<EducationQualificationDepartment> rows)
        {
            var result = new ResultViewModel();
            try
            {
                var existing = await db.EducationQualificationDepartment
                    .Where(x => x.QualificationCodeId == qualificationCodeId)
                    .ToListAsync();

                if (existing.Count > 0)
                    db.EducationQualificationDepartment.RemoveRange(existing);

                if (rows != null && rows.Count > 0)
                    await db.EducationQualificationDepartment.AddRangeAsync(rows);

                await db.SaveChangesAsync();

                result.StatusCode = 200;
                result.Description = "EducationQualificationDepartment saved successfully";
                result.Data = rows;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Description = "EducationQualificationDepartment save failed. " + ex.Message;
                if (ex.InnerException != null)
                    result.Description += " Inner: " + ex.InnerException.Message;
            }
            return result;
        }
    }
}
