using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic "Members Posted Near Home / Wife District"
/// report (#10). Maps to <c>vw_DynamicReportNearHome</c> columns (one row per
/// employee). Employee/service/personal fields come from the base view; the
/// home-district / wife-district / present-unit-join-date columns are
/// near-home-specific. The own-OR-wife AOR match filter is applied in the repo
/// (not a registry field).
/// </summary>
public static class NearHomeReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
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

        // ── Default columns (report #10 layout) ───────────────────────────
        Plain("serviceId",        "Service ID",            "ব্যক্তিগত নম্বর",          "ServiceId",      defaultVisible: true,  sortOrder: 30),
        Coded("armyRank",         "Rank",                  "পদবি",                   "ArmyRankId",     "MotherOrgRank", defaultVisible: true, sortOrder: 40),
        Plain("rabRank",          "RAB Rank",              "র‍্যাব র‍্যাঙ্ক",          "RabRank",        sortOrder: 45, hasBN: true),
        Coded("corps",            "Corps",                 "কোর",                    "CorpsId",        "Corps",         defaultVisible: true, sortOrder: 50),
        Coded("trade",            "Trade",                 "ট্রেড",                  "TradeId",        "Trade",         defaultVisible: true, sortOrder: 60),
        Plain("nameEnglish",      "Name",                  "নাম",                    "NameEnglish",    defaultVisible: true,  sortOrder: 70),
        Date( "joiningInRab",     "Date of Joining in RAB","র‍্যাবে যোগদানের তারিখ",   "JoiningDate",    defaultVisible: true,  sortOrder: 80),
        Plain("presentUnit",      "Battalion",             "ব্যাটালিয়ন",            "RABUnit",        defaultVisible: true,  sortOrder: 90, hasBN: true),
        Date( "currentUnitFrom",  "Date of Joining in Bn", "ব্যাটালিয়নে যোগদানের তারিখ","CurrentUnitFrom", defaultVisible: true, sortOrder: 100),
        Plain("ownHomeDistrict",  "Own Home District",     "নিজ জেলা",               "PermanentDistrictTypeName", defaultVisible: true, sortOrder: 110, hasBN: true, displayProp: "PermanentDistrictTypeName"),
        Plain("spouseHomeDistrict","Spouse Home District", "স্ত্রী'র জেলা",          "SpousePermanentDistrictTypeName", defaultVisible: true, sortOrder: 120, hasBN: true, displayProp: "SpousePermanentDistrictTypeName"),

        // ── Opt-in employee/service fields ────────────────────────────────
        Plain("rabId",            "RAB ID",                "র‍্যাব আইডি",            "RABID",          sortOrder: 130),
        Plain("nameBangla",       "Name (Bangla)",         "নাম (বাংলা)",            "NameBangla",     sortOrder: 131),
        Plain("nid",              "NID",                   "এনআইডি",                "NID",            sortOrder: 132),
        Coded("prefix",           "Prefix",                "প্রিফিক্স",              "PrefixId",       "Prefix",                sortOrder: 140),
        Coded("appointment",      "Appointment",           "নিয়োগ",                 "AppointmentId",  "AppointmentCategory",   sortOrder: 141),
        Coded("memberType",       "Member Type",           "সদস্য ধরন",              "MemberTypeId",   "EmployeeType",          sortOrder: 142),
        Coded("motherOrganization","Mother Org",           "মাতৃ সংস্থা",            "MotherOrganizationId", "MotherOrg",       sortOrder: 143),
        Coded("motherUnit",       "Mother Unit",           "মাতৃ ইউনিট",             "MotherUnitId",   null,                    sortOrder: 144),
        Coded("gender",           "Gender",                "লিঙ্গ",                  "GenderId",       "Gender",                sortOrder: 145),
        Coded("rabUnit",          "RAB Unit",              "র‍্যাব ইউনিট",           "RABUnitId",      "RABUNIT",               sortOrder: 146),
        Coded("officerType",      "Officer Type",          "অফিসার ধরণ",             "OfficerTypeId",  "OfficerType",           sortOrder: 147),
        Date( "dateOfCommission", "Commission Date",       "কমিশন তারিখ",            "DateOfCommission", sortOrder: 150),
        Date( "rabServiceFrom",   "RAB Service From",      "র‍্যাব স্থিতিকাল হইতে",   "RABServiceFrom", sortOrder: 151),
        Date( "rabServiceTo",     "RAB Service To",        "র‍্যাব স্থিতিকাল পর্যন্ত", "RABServiceTo",  sortOrder: 152),
        Plain("postingStatus",    "Posting Status",        "নিয়োগ অবস্থা",           "PostingStatus",  sortOrder: 153),
        Date( "dob",              "Date of Birth",         "জন্ম তারিখ",             "DOB",            sortOrder: 160),
        Coded("religion",         "Religion",              "ধর্ম",                   "ReligionId",     "Religion",  sortOrder: 161, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",       "Blood Group",           "রক্তের গ্রুপ",           "BloodGroup",     sortOrder: 162),
        Coded("maritalStatus",    "Marital Status",        "বৈবাহিক অবস্থা",         "MaritalStatusId","MaritalStatus", sortOrder: 163, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",         "Mobile",                "মোবাইল",                 "MobileNo",       sortOrder: 164),
        Plain("email",            "Email",                 "ইমেইল",                  "Email",          sortOrder: 165),

        // Award / Professional Qualification / RAB Unit hierarchy (from base view, SELECT b.*).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 166, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 167, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 168, hasBN: true),

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyNearHomeCriterion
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
