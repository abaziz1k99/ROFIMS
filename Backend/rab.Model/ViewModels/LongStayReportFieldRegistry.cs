using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog shared by the dynamic "Stay over (N) Years" and "Stay After
/// Reliever Joined" reports. Maps to <c>vw_DynamicReportLongStay</c> columns
/// (one row per employee). Employee/service/personal fields come from the
/// base view; the reliever / posted-out columns come from
/// vw_ReportLongStayNominalRoll. <c>durationOfStay</c> is a Synthetic column
/// computed CLIENT-SIDE from <c>joiningInRab</c> (total RAB tenure), so it has
/// no backing column. The two reports' distinguishing filters
/// (reliever-joined / ≥ N tenure) are request params, not registry fields.
/// </summary>
public static class LongStayReportFieldRegistry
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
        // Client-computed total RAB tenure ("Yy Mm") — no backing column.
        new()
        {
            FieldKey = "durationOfStay",
            DisplayLabel = "Duration of Stay",
            DisplayLabelBN = "অবস্থানের মেয়াদকাল",
            FieldType = ReportFieldType.Synthetic,
            Group = "Composite",
            RenderHint = "Duration",
            DefaultVisible = true,
            SortOrder = 80,
        },

        // ── Default columns ───────────────────────────────────────────────
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            defaultVisible: true,  sortOrder: 31),
        Coded("armyRank",        "Rank",              "পদবী",              "ArmyRankId",           "MotherOrgRank",         defaultVisible: true,  sortOrder: 54),
        Plain("rabRank",         "RAB Rank",          "র‍্যাব র‍্যাঙ্ক",    "RabRank",              sortOrder: 54, hasBN: true),
        Coded("motherUnit",      "Mother Unit",       "মাতৃ ইউনিট",         "MotherUnitId",         null,                    defaultVisible: true,  sortOrder: 59),
        Date( "joiningInRab",    "RAB Joining Date",  "র‍্যাবে যোগদানের তারিখ", "JoiningDate",        defaultVisible: true,  sortOrder: 73),
        Plain("presentUnit",     "Present Unit",      "ব্যাটালিয়ন",         "RABUnit",              defaultVisible: true,  sortOrder: 70, hasBN: true),
        Plain("postedOutUnit",   "Posted-out Unit",   "বদলিকৃত ইউনিট",      "PostedOutUnit",        defaultVisible: true,  sortOrder: 90, hasBN: true),
        // Filter-only: "Formal/Clearance" is a criterion on the All Posted Out
        // mode, not a projected column.
        Plain("orderFormat",     "Formal/Clearance",  "ফরমাল/ক্লিয়ারেন্স",  "OrderFormat",          defaultVisible: false, sortOrder: 91),
        Date( "postingOrderDate","Posting Order Date","প্রেষনাদেশের তারিখ",   "PostingOrderDate",     defaultVisible: true,  sortOrder: 92),
        Plain("relieverServiceId","Reliever Service ID","প্রতিস্থাপক সার্ভিস আইডি","RelieverServiceId",  sortOrder: 92),
        Date( "relieverJoiningDate","Reliever Joining Date","প্রতিস্থাপক যোগদানের তারিখ","RelieverJoiningDate", defaultVisible: true, sortOrder: 93),

        // ── Reliever identity (resolved EN/BN labels in the view) ─────────
        Plain("relieverName",    "Reliever Name",     "প্রতিস্থাপক নাম",     "RelieverName",   sortOrder: 94, hasBN: true),
        Plain("relieverRank",    "Reliever Rank",     "প্রতিস্থাপক পদবী",    "RelieverRank",   sortOrder: 95, hasBN: true),
        Plain("relieverCorps",   "Reliever Corps",    "প্রতিস্থাপক কোর",     "RelieverCorps",  sortOrder: 96, hasBN: true),
        Plain("relieverTrade",   "Reliever Trade",    "প্রতিস্থাপক ট্রেড",   "RelieverTrade",  sortOrder: 97, hasBN: true),
        Date( "possibleJoiningDate","Possible Joining Date","সম্ভাব্য যোগদানের তারিখ","PossibleJoiningDate", sortOrder: 98),
        Date( "possibleReleaseDate","Possible Release Date","সম্ভাব্য রিলিজের তারিখ","PossibleReleaseDate", sortOrder: 99),

        // ── Opt-in employee/service fields ────────────────────────────────
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 sortOrder: 55),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 sortOrder: 56),
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                sortOrder: 30),
        Plain("nameEnglish",     "Name (English)",    "নাম (ইংরেজি)",       "NameEnglish",          sortOrder: 32),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 33),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 34),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 50),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 51),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 52),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             sortOrder: 53),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 58),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 71),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 72),
        Date( "rabServiceFrom",  "RAB Service From",  "র‍্যাব স্থিতিকাল হইতে", "RABServiceFrom",       sortOrder: 74),
        Date( "rabServiceTo",    "RAB Service To",    "র‍্যাব স্থিতিকাল পর্যন্ত","RABServiceTo",         sortOrder: 75),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 76),
        Coded("officerType",     "Officer Type",      "অফিসার ধরণ",         "OfficerTypeId",        "OfficerType",           sortOrder: 77),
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

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyLongStayCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9103,
        },

        // Filter-only: org-tree node (Unit / Wing / Branch / Sub-Branch /
        // Section / Sub-Section). The frontend's org-tree picker emits the
        // checked CommonCode node ids; we match each against whichever of the
        // six placement columns it belongs to. Node ids are globally unique in
        // CommonCode, so matching across all six columns is exact (only the
        // column of the node's own level can equal it). No projection.
        new()
        {
            FieldKey = "rabOrgNode",
            DisplayLabel = "RAB Org Node",
            DisplayLabelBN = "র‍্যাব অর্গ নোড",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RABOrgNodeAny",  // sentinel — switched on in ApplyLongStayCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9104,
        },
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
