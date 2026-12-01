namespace rab.Model.Enums;

/// <summary>
/// String constants for CommonCode.CodeType values used across the application.
/// </summary>
public static class CommonCodeType
{
    // ── RAB Organisational Hierarchy ─────────────────────────────────────
    public const string RabUnit       = "RabUnit";
    public const string RABUNIT       = "RABUNIT";
    public const string RabWing       = "RabWing";
    public const string RabBranch     = "RabBranch";
    public const string RabSubBranch  = "RabSubBranch";
    public const string RabSection    = "RabSection";
    public const string RabSubSection = "RabSubSection";

    // ── Employee ─────────────────────────────────────────────────────────
    public const string Prefix              = "Prefix";
    public const string MotherOrgRank       = "MotherOrgRank";
    public const string Corps               = "Corps";
    public const string Trade               = "Trade";
    public const string Gender              = "Gender";
    public const string EmployeeType        = "EmployeeType";
    public const string AppointmentCategory = "AppointmentCategory";
    public const string Appointment         = "Appointment";
    public const string SpecialQualification = "SpecialQualification";

    // ── Address / Location ───────────────────────────────────────────────
    public const string Division   = "Division";
    public const string District   = "District";
    public const string Thana      = "Thana";
    public const string Upazila    = "Upazila";
    public const string PostOffice = "PostOffice";
    public const string Country    = "Country";

    // ── Personal ─────────────────────────────────────────────────────────
    public const string Religion      = "Religion";
    public const string MaritalStatus = "MaritalStatus";
    public const string Relationship  = "Relationship";
    public const string Occupation    = "Occupation";

    // ── Education ────────────────────────────────────────────────────────
    public const string EducationInstitution     = "EducationInstitution";
    public const string EducationInstitutionType = "EducationInstitutionType";
    public const string EducationQualification   = "EducationQualification";
    public const string EducationalDepartment    = "EducationalDepartment";
    public const string EducationSubject         = "EducationSubject";

    // ── Course ───────────────────────────────────────────────────────────
    public const string CourseName = "CourseName";
    public const string CourseType = "CourseType";

    // ── Discipline ───────────────────────────────────────────────────────
    public const string OffenseType              = "OffenseType";
    public const string OffenceType              = "OffenceType";
    public const string BriefStatementOfOffence  = "BriefStatementOfOffence";
    public const string PunishmentType           = "PunishmentType";

    // ── Leave / Visit ────────────────────────────────────────────────────
    public const string LeaveType   = "LeaveType";
    public const string SubjectType = "SubjectType";
    public const string VisitType   = "VisitType";
}
