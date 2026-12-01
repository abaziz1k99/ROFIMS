using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic "Punishment Report" (#23). Maps to
/// <c>vw_DynamicReportPunishment</c> columns (one row per employee × discipline
/// record). Employee/service fields come from the base view; the offence /
/// punishment columns are discipline-specific. The RAB + Mother-Org punishment
/// dates are exposed as DateRange fields so the frontend's two date filters
/// ("Date of Punishment (RAB)" / "Date of Punishment (MO)") ride on Criteria.
/// Member-type ACCESS scope is intentionally NOT applied for this report.
/// </summary>
public static class PunishmentReportFieldRegistry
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

        // ── Default columns (report #23 layout) ───────────────────────────
        Plain("serviceId",        "Service ID",       "ব্যক্তিগত নম্বর",      "ServiceId",      defaultVisible: true,  sortOrder: 30),
        Coded("armyRank",         "Rank",             "পদবি",               "ArmyRankId",     "MotherOrgRank", defaultVisible: true, sortOrder: 40),
        Plain("rabRank",          "RAB Rank",         "র‍্যাব র‍্যাঙ্ক",      "RabRank",        sortOrder: 45, hasBN: true),
        Coded("corps",            "Corps",            "কোর",                "CorpsId",        "Corps",         defaultVisible: false, sortOrder: 50),
        Coded("trade",            "Trade",            "ট্রেড",              "TradeId",        "Trade",         defaultVisible: false, sortOrder: 60),
        Plain("nameEnglish",      "Name",             "নাম",                "NameEnglish",    defaultVisible: true,  sortOrder: 70),
        Coded("offenseType",      "Offence Type",     "অপরাধের ধরন",         "OffenseTypeId",  "OffenceType", defaultVisible: true, sortOrder: 75),
        Coded("briefStatementOfOffence", "Short Details", "সংক্ষিপ্ত বিবরণ", "BriefStatementOfOffenceId", "BriefStatementOfOffence", defaultVisible: true, sortOrder: 76),
        Plain("offenceDetails",   "Offence Details",  "অপরাধের বিবরণ",       "OffenseDetails", defaultVisible: false, sortOrder: 80),
        Plain("punishment",       "Action by RAB",    "র‍্যাব কর্তৃক ব্যবস্থা", "PunishmentRAB",  defaultVisible: true,  sortOrder: 100, hasBN: true),
        Date( "punishmentDate",   "Date",             "তারিখ",               "PunishmentDateRAB", defaultVisible: true, sortOrder: 101),

        // ── Opt-in discipline + employee fields ───────────────────────────
        Plain("punishmentMo",     "Action by Mother Org", "মাতৃ সংস্থার ব্যবস্থা", "PunishmentMO", defaultVisible: true, sortOrder: 102, hasBN: true),
        Date( "punishmentDateMo", "Date",             "তারিখ",               "PunishmentDateMO", defaultVisible: true, sortOrder: 103),
        Date( "offenseDate",      "Offence Date",     "অপরাধের তারিখ",       "OffenseDate",    sortOrder: 104),
        Coded("punishmentBy",     "Action/Punishment By", "কার্যক্রম/শাস্তি", "PunishmentTypeRABId", "PunishmentType", sortOrder: 1046, displayProp: "PunishmentRAB"),
        Plain("disciplineAction", "Action",           "গৃহীত ব্যবস্থা",      "DisciplineAction", sortOrder: 105),
        Plain("rabId",            "RAB ID",           "র‍্যাব আইডি",         "RABID",          sortOrder: 110),
        Plain("nameBangla",       "Name (Bangla)",    "নাম (বাংলা)",         "NameBangla",     sortOrder: 111),
        Plain("nid",              "NID",              "এনআইডি",             "NID",            sortOrder: 112),
        Coded("prefix",           "Prefix",           "প্রিফিক্স",           "PrefixId",       "Prefix",                sortOrder: 120),
        Coded("appointment",      "Appointment",      "নিয়োগ",              "AppointmentId",  "AppointmentCategory",   sortOrder: 121),
        Coded("memberType",       "Member Type",      "সদস্য ধরন",           "MemberTypeId",   "EmployeeType",          sortOrder: 122),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",         "MotherOrganizationId", "MotherOrg",       sortOrder: 123),
        Coded("motherUnit",       "Mother Unit",      "মাতৃ ইউনিট",          "MotherUnitId",   null,                    sortOrder: 124),
        Coded("gender",           "Gender",           "লিঙ্গ",               "GenderId",       "Gender",                sortOrder: 125),
        Coded("rabUnit",          "RAB Unit",         "র‍্যাব ইউনিট",        "RABUnitId",      "RABUNIT",               sortOrder: 126),
        Coded("officerType",      "Officer Type",     "অফিসার ধরণ",          "OfficerTypeId",  "OfficerType",           sortOrder: 127),
        Plain("postingStatus",    "Posting Status",   "নিয়োগ অবস্থা",        "PostingStatus",  sortOrder: 130),
        Date( "dob",              "Date of Birth",    "জন্ম তারিখ",          "DOB",            sortOrder: 140),
        Coded("religion",         "Religion",         "ধর্ম",               "ReligionId",     "Religion",  sortOrder: 141, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",       "Blood Group",      "রক্তের গ্রুপ",        "BloodGroup",     sortOrder: 142),
        Coded("maritalStatus",    "Marital Status",   "বৈবাহিক অবস্থা",      "MaritalStatusId","MaritalStatus", sortOrder: 143, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",         "Mobile",           "মোবাইল",             "MobileNo",       sortOrder: 144),
        Plain("email",            "Email",            "ইমেইল",              "Email",          sortOrder: 145),

        // Award / Professional Qualification / RAB Unit hierarchy (from base view, SELECT b.*).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 146, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 147, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 148, hasBN: true),

        // ── Filter-only (criteria, not default columns) ───────────────────
        new()
        {
            FieldKey = "rabOrgNode",
            DisplayLabel = "RAB Unit",
            DisplayLabelBN = "র‍্যাব ইউনিট",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RABOrgNodeAny",
            Group = "Service",
            RenderHint = "Plain",
            SortOrder = 199,
        },
        new()
        {
            FieldKey = "isRTU",
            DisplayLabel = "RTU for Discipline Case (With Court of Inquiry)",
            DisplayLabelBN = "শৃঙ্খলা মামলায় আরটিইউ (তদন্ত কমিটিসহ)",
            FieldType = ReportFieldType.Boolean,
            EntityProperty = "IsRTU",
            Group = "Service",
            RenderHint = "Plain",
            SortOrder = 200,
        },
        new()
        {
            FieldKey = "motherOrgTaken",
            DisplayLabel = "Punishment by Mother Org",
            DisplayLabelBN = "মাতৃ সংস্থার শাস্তি",
            FieldType = ReportFieldType.Boolean,
            EntityProperty = "PunishmentTypeMotherOrgId",
            Group = "Service",
            RenderHint = "Plain",
            SortOrder = 201,
        },

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyPunishmentCriterion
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
