using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic RFTS-completion report. Employee/service
/// fields map to <c>vw_DynamicReportEmployeeBase</c> columns (one row per
/// employee); the four RFTS columns (<c>latestCourseNo</c>,
/// <c>latestCourseDateFrom</c>, <c>latestCourseDateTo</c>,
/// <c>coursesCompleted</c>) are <see cref="ReportFieldType.Synthetic"/> — they
/// have no backing view column and are injected by the repository from the
/// per-employee RftsTraining aggregate (only meaningful for the "Completed"
/// view). The Completed/NotCompleted toggle and course-window filters are
/// request params, not registry fields.
/// </summary>
public static class RftsReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
        new()
        {
            FieldKey = "personnel",
            DisplayLabel = "Personnel",
            DisplayLabelBN = "সদস্য",
            FieldType = ReportFieldType.Composite,
            Group = "Composite",
            RenderHint = "PersonnelComposite",
            UnderlyingFields = new[] {
                "nameEnglish", "nameBangla",
                "armyRank", "armyRankBN",
                "motherOrganization", "motherOrganizationBN",
                "serviceId",
            },
            DefaultVisible = true,
            SortOrder = 20,
        },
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

        // ── RFTS course columns (computed in C#; Completed view only) ─────
        Synthetic("latestCourseNo",       "Latest Course No", "সর্বশেষ কোর্স নং",  "Plain", defaultVisible: true,  sortOrder: 90),
        Synthetic("latestCourseDateFrom", "From",             "হইতে",             "Date",  defaultVisible: true,  sortOrder: 91),
        Synthetic("latestCourseDateTo",   "To",               "পর্যন্ত",           "Date",  defaultVisible: true,  sortOrder: 92),
        Synthetic("coursesCompleted",     "Courses Completed","সম্পন্ন কোর্স",     "Plain", sortOrder: 93),

        // ── Default identity columns ──────────────────────────────────────
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                defaultVisible: true,  sortOrder: 30),
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            defaultVisible: true,  sortOrder: 31),
        Coded("armyRank",        "Rank",              "পদবী",              "ArmyRankId",           "MotherOrgRank",         defaultVisible: true,  sortOrder: 54),
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 defaultVisible: true,  sortOrder: 55),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 defaultVisible: true,  sortOrder: 56),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             defaultVisible: true,  sortOrder: 53),

        // ── Opt-in employee/service/personal fields ───────────────────────
        // Underlying field of the "personnel" composite — must be registered so
        // ProjectRftsRow emits nameEnglish; otherwise the Name column falls back
        // to the Bangla name in both languages (never toggles).
        Plain("nameEnglish",     "Name",              "নাম",               "NameEnglish",          sortOrder: 32),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 33),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 34),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 50),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 51),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 52),
        Plain("tradeRemarks",    "Trade Remarks",     "ট্রেড মন্তব্য",      "TradeRemarks",         sortOrder: 57),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 58),
        Coded("motherUnit",      "Mother Unit",       "মাতৃ ইউনিট",         "MotherUnitId",         null,                    sortOrder: 59),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 71),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 72),
        Date( "joiningInRab",    "RAB Joining Date",  "র‍্যাবে যোগদানের তারিখ", "JoiningDate",        sortOrder: 73),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 76),
        Coded("officerType",     "Officer Type",      "অফিসার ধরণ",         "OfficerTypeId",        "OfficerType",           sortOrder: 77),
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),

        // Award / Professional Qualification / RAB Unit hierarchy (base view columns).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 106, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 107, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 108, hasBN: true),

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9103,
        },
    };

    /// <summary>RFTS-computed column — no backing view column; the repository
    /// injects its value from the RftsTraining aggregate.</summary>
    private static ReportFieldDefinition Synthetic(
        string key, string en, string bn, string renderHint,
        bool defaultVisible = false, int sortOrder = 999) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Synthetic,
            EntityProperty = null, DisplayProperty = null,
            Group = "Rfts",
            RenderHint = renderHint,
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    private static ReportFieldDefinition Plain(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999, bool hasBN = false) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            DisplayPropertyBN = hasBN ? entityProp + "BN" : null,
            Group = key == "bloodGroup" || key == "mobileNo" || key == "email"
                ? "Personal" : "Service",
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
        return new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.ExactId,
            EntityProperty = entityProp,
            DisplayProperty = display,
            DisplayPropertyBN = hasBN ? display + "BN" : null,
            CodeType = codeType,
            Group = key == "religion" || key == "maritalStatus" ? "Personal" : "Service",
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };
    }

    private static ReportFieldDefinition Date(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.DateRange,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            Group = key == "dob" ? "Personal" : "Service",
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    public static List<ReportFieldDefinition> GetAllFields() => AllFields.ToList();

    public static ReportFieldDefinition GetField(string fieldKey) =>
        AllFields.FirstOrDefault(f => f.FieldKey == fieldKey);

    public static IEnumerable<ReportFieldDefinition> GetDefaultVisible() =>
        AllFields.Where(f => f.DefaultVisible).OrderBy(f => f.SortOrder);
}
