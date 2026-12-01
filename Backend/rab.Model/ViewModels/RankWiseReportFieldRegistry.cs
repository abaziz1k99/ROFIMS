using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the "Rank-wise Report". Reuses the
/// <c>vw_DynamicReportNearHome</c> projection (<see cref="rab.Models.DynamicReportNearHomeView"/>)
/// — it already carries the base employee columns plus the own/spouse home
/// district and the joining-in-present-unit date. The report requires a single
/// Mother Org + Rank selection (enforced in the frontend); no AOR match filter.
/// Columns mirror the printed rank-wise nominal roll.
/// </summary>
public static class RankWiseReportFieldRegistry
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
            DefaultVisible = false,
            SortOrder = 20,
        },

        // ── Default columns (printed rank-wise layout) ────────────────────
        Plain("serviceId",        "Service ID",        "ব্যক্তিগত নম্বর",       "ServiceId",      defaultVisible: true,  sortOrder: 30),
        Coded("armyRank",         "Rank",              "পদবি",                "ArmyRankId",     "MotherOrgRank", defaultVisible: true, sortOrder: 40),
        Plain("rabRank",          "RAB Rank",          "র‍্যাব র‍্যাঙ্ক",       "RabRank",        sortOrder: 45, hasBN: true),
        Plain("nameEnglish",      "Name",              "নাম",                 "NameEnglish",    defaultVisible: true,  sortOrder: 50),
        Plain("ownHomeDistrict",  "Own Home District", "নিজ জেলা",            "PermanentDistrictTypeName", defaultVisible: true, sortOrder: 60, hasBN: true, displayProp: "PermanentDistrictTypeName"),
        Plain("spouseHomeDistrict","Spouse District",  "স্ত্রীর জেলা",         "SpousePermanentDistrictTypeName", defaultVisible: true, sortOrder: 70, hasBN: true, displayProp: "SpousePermanentDistrictTypeName"),
        Coded("motherUnit",       "Mother Unit",       "মাতৃ ইউনিট",          "MotherUnitId",   null,           defaultVisible: true, sortOrder: 80),
        Date( "dob",              "Date of Birth",     "জন্ম তারিখ",          "DOB",            defaultVisible: true, sortOrder: 90),
        Date( "joiningInRab",     "Date of Joining in RAB","র‍্যাবে যোগদানের তারিখ","JoiningDate", defaultVisible: true, sortOrder: 100),
        Date( "joiningPresentUnit","Joining in Present Unit","বর্তমান ইউনিটে যোগদান","CurrentUnitFrom", defaultVisible: true, sortOrder: 110),
        Plain("presentWorkplace", "Present Workplace", "বর্তমান কর্মস্থল",     "RABUnit",        defaultVisible: true, sortOrder: 120, hasBN: true),

        // ── Opt-in fields ─────────────────────────────────────────────────
        Plain("nameBangla",       "Name (Bangla)",     "নাম (বাংলা)",         "NameBangla",     sortOrder: 130),
        Plain("rabId",            "RAB ID",            "র‍্যাব আইডি",          "RABID",          sortOrder: 131),
        Plain("nid",              "NID",               "এনআইডি",              "NID",            sortOrder: 132),
        Coded("corps",            "Corps",             "কোর",                 "CorpsId",        "Corps",                 sortOrder: 140),
        Coded("trade",            "Trade",             "ট্রেড",               "TradeId",        "Trade",                 sortOrder: 141),
        Coded("prefix",           "Prefix",            "প্রিফিক্স",            "PrefixId",       "Prefix",                sortOrder: 142),
        Coded("appointment",      "Appointment",       "নিয়োগ",               "AppointmentId",  "AppointmentCategory",   sortOrder: 143),
        Coded("memberType",       "Member Type",       "সদস্য ধরন",            "MemberTypeId",   "EmployeeType",          sortOrder: 144),
        Coded("motherOrganization","Mother Org",       "মাতৃ সংস্থা",          "MotherOrganizationId", "MotherOrg",       sortOrder: 145),
        Coded("gender",           "Gender",            "লিঙ্গ",                "GenderId",       "Gender",                sortOrder: 146),
        Coded("rabUnit",          "RAB Unit",          "র‍্যাব ইউনিট",         "RABUnitId",      "RABUNIT",               sortOrder: 147),
        Coded("officerType",      "Officer Type",      "অফিসার ধরণ",           "OfficerTypeId",  "OfficerType",           sortOrder: 148),
        Date( "dateOfCommission", "Commission Date",   "কমিশন তারিখ",          "DateOfCommission", sortOrder: 150),
        Plain("postingStatus",    "Posting Status",    "নিয়োগ অবস্থা",         "PostingStatus",  sortOrder: 151),
        Coded("religion",         "Religion",          "ধর্ম",                "ReligionId",     "Religion",  sortOrder: 152, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",       "Blood Group",       "রক্তের গ্রুপ",         "BloodGroup",     sortOrder: 153),
        Coded("maritalStatus",    "Marital Status",    "বৈবাহিক অবস্থা",       "MaritalStatusId","MaritalStatus", sortOrder: 154, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",         "Mobile",            "মোবাইল",              "MobileNo",       sortOrder: 155),
        Plain("email",            "Email",             "ইমেইল",               "Email",          sortOrder: 156),

        // Award / Professional Qualification / RAB Unit hierarchy (from base view, SELECT b.*).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 157, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 158, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 159, hasBN: true),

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
