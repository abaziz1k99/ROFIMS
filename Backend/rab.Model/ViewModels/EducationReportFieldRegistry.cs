using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the standalone Education report. Reads from
/// <c>vw_DynamicReportEmployeeEducation</c> — one row per (employee ×
/// education record). Parallel to <see cref="CourseReportFieldRegistry"/>.
///
/// Education-specific fields cover the columns on EducationInfo
/// (ExamName / InstituteType / InstituteName / DepartmentName /
/// SubjectName / Grade / GradePoint / PassingYear / dates / Remarks),
/// each resolved to bilingual labels via the view's CommonCode joins.
/// Shared employee fields reuse the same FieldKeys as ReportFieldRegistry
/// so the frontend's plainColumnPropertyMap can be reused.
/// </summary>
public static class EducationReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
        // ── Synthetic ─────────────────────────────────────────────────────
        new()
        {
            FieldKey = "ser",
            DisplayLabel = "Ser",
            DisplayLabelBN = "ক্রঃ",
            FieldType = ReportFieldType.Synthetic,
            Group = "Composite",
            RenderHint = "Serial",
            DefaultVisible = true,
            SortOrder = 10,
        },

        // ── Composite virtual columns ────────────────────────────────────
        new()
        {
            FieldKey = "rabPersonnel",
            DisplayLabel = "RAB Personnel",
            DisplayLabelBN = "র‍্যাব সদস্য",
            FieldType = ReportFieldType.Composite,
            Group = "Composite",
            RenderHint = "RabPersonnelComposite",
            UnderlyingFields = new[] {
                "nameEnglish", "nameBangla",
                "armyRank", "armyRankBN",
                "motherOrganization", "motherOrganizationBN",
                "serviceId",
            },
            DefaultVisible = true,
            SortOrder = 20,
        },

        // ── Education-specific fields (defining columns) ────────────────
        Coded("examName",           "Exam / Degree",       "পরীক্ষা / ডিগ্রি",     "ExamNameId",         "EducationQualification",   defaultVisible: true,  sortOrder: 30),
        Coded("instituteType",      "Institute Type",      "প্রতিষ্ঠানের ধরন",     "InstituteTypeId",    "EducationInstitutionType", sortOrder: 31),
        Coded("instituteName",      "Institute Name",      "প্রতিষ্ঠানের নাম",     "InstituteNameId",    "EducationInstitution",     defaultVisible: true,  sortOrder: 32),
        Coded("departmentName",     "Department",          "বিভাগ",               "DepartmentNameId",   "EducationalDepartment",    sortOrder: 33),
        Coded("subjectName",        "Subject",             "বিষয়",                 "SubjectNameId",      "EducationSubject",         defaultVisible: true,  sortOrder: 34),
        Coded("grade",              "Result / Grade",      "ফলাফল / গ্রেড",       "GradeId",            "EducationResult",          defaultVisible: true,  sortOrder: 35),
        Plain("gradePoint",         "Grade Point",         "গ্রেড পয়েন্ট",         "GradePoint",         sortOrder: 36, group: "Education"),
        Plain("passingYear",        "Passing Year",        "পাসের বছর",            "PassingYear",        defaultVisible: true,  sortOrder: 37, group: "Education"),
        Date( "educationDateFrom",  "From Date",           "শুরু তারিখ",          "EducationDateFrom",  sortOrder: 38, group: "Education"),
        Date( "educationDateTo",    "To Date",             "শেষ তারিখ",           "EducationDateTo",    sortOrder: 39, group: "Education"),
        Plain("educationRemarks",   "Remarks",             "মন্তব্য",             "EducationRemarks",   defaultVisible: true,  sortOrder: 40, group: "Education"),

        // ── Service / posting fields (mirror ReportFieldRegistry) ────────
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                defaultVisible: true,  sortOrder: 50),
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            sortOrder: 51),
        Plain("nameEnglish",     "Name (English)",    "নাম (ইংরেজি)",       "NameEnglish",          sortOrder: 52),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 53),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 54),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 60),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 61),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 62),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             sortOrder: 63),
        Coded("armyRank",        "Rank",              "র‍্যাঙ্ক",          "ArmyRankId",           "MotherOrgRank",         sortOrder: 64),
        new() { FieldKey = "rabRank", DisplayLabel = "RAB Rank", DisplayLabelBN = "র‍্যাব র‍্যাঙ্ক", FieldType = ReportFieldType.Text, EntityProperty = "RabRank", DisplayProperty = "RabRank", DisplayPropertyBN = "RabRankBN", Group = "Service", RenderHint = "Plain", DefaultVisible = false, SortOrder = 64 },
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 sortOrder: 65),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 sortOrder: 66),
        Plain("tradeRemarks",    "Trade Remarks",     "ট্রেড মন্তব্য",      "TradeRemarks",         sortOrder: 67),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 68),
        Coded("motherUnit",      "Last Unit",         "শেষ ইউনিট",          "MotherUnitId",         null,                    sortOrder: 69),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 80),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 81),
        Date( "joiningDate",     "Joining Date",      "যোগদান তারিখ",        "JoiningDate",          sortOrder: 82),
        Date( "rabServiceFrom",  "RAB Joining Date",  "র‍্যাবে যোগদান তারিখ", "RABServiceFrom",       sortOrder: 83),
        Date( "rabServiceTo",    "RAB End Date",      "র‍্যাব শেষ তারিখ",    "RABServiceTo",         sortOrder: 84),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 85),

        // ── Personal fields ──────────────────────────────────────────────
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),

        // Internal filter — picker → fetch handoff.
        new ReportFieldDefinition
        {
            FieldKey = "employeeIdRaw",
            DisplayLabel = "Employee Id",
            DisplayLabelBN = "এমপ্লয়ি আইডি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EmployeeID",
            DisplayProperty = "EmployeeID",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9000,
        },
    };

    private static ReportFieldDefinition Plain(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999,
        string group = null) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            Group = group
                ?? (key == "dob" || key == "bloodGroup" || key == "mobileNo"
                    || key == "email" || key == "religion" || key == "maritalStatus"
                        ? "Personal" : "Service"),
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    private static ReportFieldDefinition Coded(
        string key, string en, string bn, string entityProp, string codeType,
        bool defaultVisible = false, int sortOrder = 999,
        string displayProp = null, bool hasBN = true)
    {
        var defaultDisplay = entityProp != null && entityProp.EndsWith("Id")
            ? entityProp.Substring(0, entityProp.Length - 2)
            : entityProp;
        var display = displayProp ?? defaultDisplay;
        return new ReportFieldDefinition
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.ExactId,
            EntityProperty = entityProp,
            DisplayProperty = display,
            DisplayPropertyBN = hasBN ? display + "BN" : null,
            CodeType = codeType,
            Group = key.StartsWith("exam") || key.StartsWith("institute")
                 || key == "departmentName" || key == "subjectName" || key == "grade"
                    ? "Education"
                    : (key == "religion" || key == "maritalStatus" ? "Personal" : "Service"),
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };
    }

    private static ReportFieldDefinition Date(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999, string group = null) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.DateRange,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            Group = group ?? (key == "dob" ? "Personal" : "Service"),
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    public static List<ReportFieldDefinition> GetAllFields() => AllFields.ToList();

    public static ReportFieldDefinition GetField(string fieldKey) =>
        AllFields.FirstOrDefault(f => f.FieldKey == fieldKey);

    public static IEnumerable<ReportFieldDefinition> GetDefaultVisible() =>
        AllFields.Where(f => f.DefaultVisible).OrderBy(f => f.SortOrder);
}
