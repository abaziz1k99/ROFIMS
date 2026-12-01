using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>
    /// Request payload for saving the full set of departments mapped to one
    /// EducationQualification. The save is a replace-set: existing rows for the
    /// qualification are removed and recreated from DepartmentCodeIds.
    /// </summary>
    public class EducationQualificationDepartmentSaveDto
    {
        public int QualificationCodeId { get; set; }
        public List<int> DepartmentCodeIds { get; set; } = new List<int>();
        public int OrgId { get; set; }
        public bool Status { get; set; } = true;
        public string CreatedBy { get; set; }
        public string LastUpdatedBy { get; set; }
    }
}
