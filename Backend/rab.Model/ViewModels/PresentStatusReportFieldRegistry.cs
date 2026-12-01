using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the overall "Employee Present-Status Report". Maps to
/// <c>vw_DynamicReportPresentStatus</c> columns (one row per member, latest
/// status). Employee/service fields come from the base view; the status type /
/// date / detail columns are present-status-specific. The selected status type
/// is a request param (<c>PresentStatusTypeFilter</c>), not a registry field.
/// </summary>
public static class PresentStatusReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
        new()
        {
            FieldKey = "ser",
            DisplayLabel = "Ser",
            DisplayLabelBN = "ক্রমিক",
            FieldType = ReportFieldType.Synthetic,
            Group = "Composite",
            RenderHint = "Serial",
            DefaultVisible = true,
            SortOrder = 10,
        },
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

        // ── Default columns ───────────────────────────────────────────────
        Plain("serviceId",        "Service ID",       "ব্যক্তিগত নম্বর",      "ServiceId",      defaultVisible: true,  sortOrder: 30),
        Coded("armyRank",         "Rank",             "পদবি",               "ArmyRankId",     "MotherOrgRank", defaultVisible: true, sortOrder: 40),
        Plain("rabRank",          "RAB Rank",         "র‍্যাব র‍্যাঙ্ক",      "RabRank",        sortOrder: 45, hasBN: true),
        Coded("corps",            "Corps",            "কোর",                "CorpsId",        "Corps",         defaultVisible: true, sortOrder: 50),
        Coded("trade",            "Trade",            "ট্রেড",              "TradeId",        "Trade",         defaultVisible: true, sortOrder: 60),
        Plain("nameEnglish",      "Name",             "নাম",                "NameEnglish",    defaultVisible: true,  sortOrder: 70),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",         "MotherOrganizationId", "MotherOrg", defaultVisible: true, sortOrder: 80),
        Plain("presentUnit",      "Present Unit",     "বর্তমান ইউনিট",       "RABUnit",        defaultVisible: true,  sortOrder: 90, hasBN: true),
        Plain("presentStatus",    "Present Status",   "বর্তমান অবস্থা",      "PresentStatusType", defaultVisible: true, sortOrder: 100),
        Date( "statusDate",       "Status Date",      "অবস্থার তারিখ",       "PresentStatusDate", defaultVisible: true, sortOrder: 110),
        Plain("statusDetails",    "Status Details",   "বিবরণ",              "PresentStatusDetails", defaultVisible: true, sortOrder: 120),

        // ── Status-type-specific opt-in columns (each status fills its own) ─
        Date( "dateOfRelease",    "Date of Release",  "রিলিজের তারিখ",       "DateOfRelease",  sortOrder: 113),
        Date( "reduceFromRab",    "Reduce from RAB",  "র‍্যাব শক্তি হ্রাসের তারিখ","ReduceFromRABStrength", sortOrder: 114),
        Plain("transferredUnit",  "Transferred Unit (RTU)","বদলিকৃত ইউনিট (আরটিইউ)","TransferredUnit", sortOrder: 115, hasBN: true),
        Plain("motherOrgTransferredUnit","Transferred Unit (RPO)","বদলিকৃত ইউনিট (মাতৃ সংস্থা)","MotherOrgTransferredUnit", sortOrder: 116, hasBN: true),
        Plain("rtuCause",         "RTU Cause",        "আরটিইউ কারণ",         "RTUCause",       sortOrder: 117),
        Plain("deceasedReason",   "Deceased Reason",  "মৃত্যুর কারণ",        "DeceasedReason", sortOrder: 118),
        Plain("deceasedPlace",    "Deceased Place",   "মৃত্যুর স্থান",       "DeceasedPlace",  sortOrder: 119),
        Plain("absentType",       "Absent Type",      "অনুপস্থিতির ধরন",     "AbsentType",     sortOrder: 120, hasBN: true),
        Plain("absentReport",     "Absent Report",    "অনুপস্থিতির প্রতিবেদন","AbsentReport",   sortOrder: 121),
        Plain("incidentDetails",  "Incident Details", "ঘটনার বিবরণ",         "IncidentDetails",sortOrder: 122),
        Plain("inquiryReport",    "Inquiry Report",   "তদন্ত প্রতিবেদন",     "InquiryReport",  sortOrder: 123),

        // ── Opt-in fields ─────────────────────────────────────────────────
        Plain("lastUnit",         "Last Unit",        "সর্বশেষ ইউনিট",       "LastUnit",       sortOrder: 124, hasBN: true),
        Plain("rabId",            "RAB ID",           "র‍্যাব আইডি",         "RABID",          sortOrder: 130),
        Plain("nameBangla",       "Name (Bangla)",    "নাম (বাংলা)",         "NameBangla",     sortOrder: 131),
        Plain("nid",              "NID",              "এনআইডি",             "NID",            sortOrder: 132),
        Coded("prefix",           "Prefix",           "প্রিফিক্স",           "PrefixId",       "Prefix",                sortOrder: 140),
        Coded("appointment",      "Appointment",      "নিয়োগ",              "AppointmentId",  "AppointmentCategory",   sortOrder: 141),
        Coded("memberType",       "Member Type",      "সদস্য ধরন",           "MemberTypeId",   "EmployeeType",          sortOrder: 142),
        Coded("motherUnit",       "Mother Unit",      "মাতৃ ইউনিট",          "MotherUnitId",   null,                    sortOrder: 143),
        Coded("gender",           "Gender",           "লিঙ্গ",               "GenderId",       "Gender",                sortOrder: 144),
        Coded("rabUnit",          "RAB Unit",         "র‍্যাব ইউনিট",        "RABUnitId",      "RABUNIT",               sortOrder: 145),
        Coded("officerType",      "Officer Type",     "অফিসার ধরণ",          "OfficerTypeId",  "OfficerType",           sortOrder: 146),
        Date( "joiningInRab",     "RAB Joining Date", "র‍্যাবে যোগদানের তারিখ","JoiningDate",   sortOrder: 150),
        Date( "dob",              "Date of Birth",    "জন্ম তারিখ",          "DOB",            sortOrder: 151),
        Coded("religion",         "Religion",         "ধর্ম",               "ReligionId",     "Religion",  sortOrder: 152, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",       "Blood Group",      "রক্তের গ্রুপ",        "BloodGroup",     sortOrder: 153),
        Coded("maritalStatus",    "Marital Status",   "বৈবাহিক অবস্থা",      "MaritalStatusId","MaritalStatus", sortOrder: 154, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",         "Mobile",           "মোবাইল",             "MobileNo",       sortOrder: 155),
        Plain("email",            "Email",            "ইমেইল",              "Email",          sortOrder: 156),

        // ── Award / Professional Qualification / RAB Unit hierarchy ──────────
        // Inherited from vw_DynamicReportEmployeeBase (SELECT b.*); surfaced so
        // the report can fold them into the Name cell / show the full unit path.
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 157, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 158, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট (পূর্ণ)","RABUnitHierarchy", sortOrder: 159, hasBN: true),

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyPresentStatusCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9103,
        },
    };

    private static ReportFieldDefinition Plain(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999, bool hasBN = false,
        string displayProp = null) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = displayProp ?? entityProp,
            DisplayPropertyBN = hasBN ? (displayProp ?? entityProp) + "BN" : null,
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
