using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the standalone Course report. Reads from
/// <c>vw_DynamicReportEmployeeCourse</c> — one row per (employee × course).
///
/// Adds the course-specific fields (CourseId, CourseName, CourseType,
/// TrainingInstitute, Country, dates, Result, Auth, Remarks) on top of the
/// same service/personal fields the employee registry exposes. Field keys
/// for shared fields are IDENTICAL to <see cref="ReportFieldRegistry"/> so
/// the frontend can use the same plainColumnPropertyMap.
/// </summary>
public static class CourseReportFieldRegistry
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

        // ── Course-specific fields (defining columns) ────────────────────
        Coded("courseName",         "Course / Batch",  "কোর্স / ব্যাচ",     "CourseNameId",       "CourseName",       defaultVisible: true,  sortOrder: 30),
        Coded("courseType",         "Course Type",     "কোর্সের ধরন",       "CourseTypeId",       "CourseType",       sortOrder: 31),
        Plain("courseNo",           "Course No",       "কোর্স নম্বর",        "CourseNo",           sortOrder: 32, group: "Course"),
        Coded("trainingInstitute",  "Training Inst",   "প্রশিক্ষণ প্রতিষ্ঠান", "TrainingInstituteId", null,             sortOrder: 33, displayProp: "TrainingInstitute"),
        Coded("country",            "Country",         "দেশ",              "CountryId",          "Country",          sortOrder: 34),
        Plain("courseAddress",      "Address",         "ঠিকানা",            "CourseAddress",      sortOrder: 35, group: "Course"),
        Date( "courseDateFrom",     "From Date",       "শুরু তারিখ",         "CourseDateFrom",     defaultVisible: true,  sortOrder: 36, group: "Course"),
        Date( "courseDateTo",       "To Date",         "শেষ তারিখ",         "CourseDateTo",       defaultVisible: true,  sortOrder: 37, group: "Course"),
        Plain("courseResult",       "Result",          "ফলাফল",             "CourseResult",       defaultVisible: true,  sortOrder: 38, group: "Course"),
        Plain("courseAuth",         "Auth",            "প্রমাণ",            "CourseAuth",         sortOrder: 39, group: "Course"),
        Plain("courseRemarks",      "Course Remarks",  "কোর্স মন্তব্য",      "CourseRemarks",      sortOrder: 40, group: "Course"),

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

        // Internal filter — lets the frontend re-load courses for a
        // specifically picked EmployeeID after the multi-member picker.
        // Not shown in any picker UI (Group=Internal); DefaultVisible=false.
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

        // ── Personal fields ──────────────────────────────────────────────
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),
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
            Group = key.StartsWith("course") || key == "courseName" || key == "courseType"
                 || key == "trainingInstitute" || key == "country"
                    ? "Course"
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
