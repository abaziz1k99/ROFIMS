using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic Death Member report. Deceased-cardinality
/// counterpart to <see cref="ReportFieldRegistry"/> — maps to
/// <c>vw_DynamicReportDeceased</c> columns (one row per deceased member).
///
/// The view is built on top of vw_DynamicReportEmployeeBase, so every
/// employee/service/personal column is available under the SAME column name
/// the employee registry uses; this registry simply curates which of them the
/// Death Member picker exposes, then adds the three deceased-specific fields
/// (<c>dateOfDeath</c>, <c>deceasedReason</c>, <c>lastUnit</c>). The deceased
/// membership filter is baked into the view, so it is NOT a registry field.
///
/// Same three responsibilities as the employee registry:
///   1. Source-of-truth for the frontend column picker + filter builder.
///   2. Whitelist for backend filter clauses (only listed fields are filterable).
///   3. Marks the <c>personnel</c> composite so the renderer draws the
///      multi-line cell the formal RAB layout uses.
/// </summary>
public static class DeceasedReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
        // ── Composite + synthetic ─────────────────────────────────────────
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

        // ── Default Death Member columns ──────────────────────────────────
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            defaultVisible: true,  sortOrder: 31),
        Coded("armyRank",        "Rank",              "পদবী",              "ArmyRankId",           "MotherOrgRank",         defaultVisible: true,  sortOrder: 54),
        Plain("rabRank",         "RAB Rank",          "র‍্যাব র‍্যাঙ্ক",    "RabRank",              sortOrder: 54, hasBN: true),
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 defaultVisible: true,  sortOrder: 55),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 defaultVisible: true,  sortOrder: 56),
        // RAB Joining Date — column is JoiningDate; key kept as joiningInRab to
        // match the legacy Death Member row shape the frontend already renders.
        Date( "joiningInRab",    "RAB Joining Date",  "র‍্যাবে যোগদানের তারিখ", "JoiningDate",        defaultVisible: true,  sortOrder: 73),

        // ── Deceased-specific columns (default-visible) ───────────────────
        // LastUnit / LastUnitBN come from the view's most-recent
        // PreviousRABServiceInfo OUTER APPLY (regardless of IsCurrentlyActive).
        Plain("lastUnit",        "Last Bn/Wg",        "সর্বশেষ ইউনিট",      "LastUnit",             defaultVisible: true,  sortOrder: 70, hasBN: true),
        Date( "dateOfDeath",     "Date of Death",     "মৃত্যুবরণের তারিখ",   "DateOfDeath",          defaultVisible: true,  sortOrder: 90),
        Plain("deceasedReason",  "Death Reason",      "মৃত্যুর কারণ",       "DeceasedReason",       defaultVisible: true,  sortOrder: 91),

        // ── Opt-in employee/service fields (hidden by default) ────────────
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                sortOrder: 30),
        Plain("nameEnglish",     "Name (English)",    "নাম (ইংরেজি)",       "NameEnglish",          sortOrder: 32),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 33),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 34),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 50),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 51),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 52),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             sortOrder: 53),
        Plain("tradeRemarks",    "Trade Remarks",     "ট্রেড মন্তব্য",      "TradeRemarks",         sortOrder: 57),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 58),
        Coded("motherUnit",      "Mother Unit",       "মাতৃ ইউনিট",         "MotherUnitId",         null,                    sortOrder: 59),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 71),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 72),
        Date( "rabServiceFrom",  "RAB Service From",  "র‍্যাব স্থিতিকাল হইতে", "RABServiceFrom",       sortOrder: 74),
        Date( "rabServiceTo",    "RAB Service To",    "র‍্যাব স্থিতিকাল পর্যন্ত","RABServiceTo",         sortOrder: 75),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 76),
        Coded("officerType",     "Officer Type",      "অফিসার ধরণ",         "OfficerTypeId",        "OfficerType",           sortOrder: 77),

        // ── Personal fields ───────────────────────────────────────────────
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),

        // Award / Professional Qualification / RAB Unit hierarchy (from base view, SELECT b.*).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 106, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 107, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 108, hasBN: true),
    };

    // ── Helper factories (identical semantics to ReportFieldRegistry) ─────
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
