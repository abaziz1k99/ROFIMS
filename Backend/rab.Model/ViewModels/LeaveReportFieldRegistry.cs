using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic "Members on Leave" report (leave-application /
/// history). Maps to <c>vw_DynamicReportLeave</c> columns (one row per approved
/// LeaveApplication). Employee/service fields come from the base view; the leave
/// type + from/to + day-count + reliever columns are leave-specific. The
/// Approved-only membership + on-leave / leave-window filter are applied in the
/// repo (not registry fields).
/// </summary>
public static class LeaveReportFieldRegistry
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
        Plain("serviceId",       "Service ID",       "ব্যক্তিগত নম্বর",      "ServiceId",      defaultVisible: true,  sortOrder: 30),
        Coded("armyRank",        "Rank",             "পদবি",               "ArmyRankId",     "MotherOrgRank", defaultVisible: true, sortOrder: 40),
        Plain("rabRank",         "RAB Rank",         "র‍্যাব র‍্যাঙ্ক",      "RabRank",        sortOrder: 45, hasBN: true),
        Coded("corps",           "Corps",            "কোর",                "CorpsId",        "Corps",         defaultVisible: true, sortOrder: 50),
        Coded("trade",           "Trade",            "ট্রেড",              "TradeId",        "Trade",         defaultVisible: true, sortOrder: 60),
        Plain("nameEnglish",     "Name",             "নাম",                "NameEnglish",    defaultVisible: true,  sortOrder: 70),
        Coded("leaveType",       "Leave Type",       "ছুটির ধরন",          "LeaveTypeId",    "LeaveType",     defaultVisible: true, sortOrder: 80, displayProp: "LeaveType", hasBN: true),
        Date( "leaveFrom",       "Leave From",       "ছুটি শুরুর তারিখ",   "LeaveFrom",      defaultVisible: true, sortOrder: 90),
        Date( "leaveTo",         "Leave To",         "ছুটি শেষের তারিখ",     "LeaveTo",        defaultVisible: true, sortOrder: 100),
        Plain("leaveDays",       "Leave Duration",   "ছুটির মেয়াদকাল",      "LeaveDays",      defaultVisible: true, sortOrder: 105),

        // ── Opt-in leave + employee fields ────────────────────────────────
        Plain("leaveCertificateNo","Leave Cert. No.","ছুটির সনদপত্র নং",    "LeaveCertificateNo", sortOrder: 106),
        Plain("relieverName",    "Reliever",         "পরিবর্তে দায়িত্বপ্রাপ্ত","RelieverName", sortOrder: 107, hasBN: true),
        Plain("addressDuringLeave","Leave Address",  "ছুটিকালীন ঠিকানা",     "AddressDuringLeave", sortOrder: 108),
        Plain("rabId",           "RAB ID",           "র‍্যাব আইডি",         "RABID",          sortOrder: 110),
        Plain("nameBangla",      "Name (Bangla)",    "নাম (বাংলা)",         "NameBangla",     sortOrder: 111),
        Plain("nid",             "NID",              "এনআইডি",             "NID",            sortOrder: 112),
        Coded("prefix",          "Prefix",           "প্রিফিক্স",           "PrefixId",       "Prefix",                sortOrder: 120),
        Coded("appointment",     "Appointment",      "নিয়োগ",              "AppointmentId",  "AppointmentCategory",   sortOrder: 121),
        Coded("memberType",      "Member Type",      "সদস্য ধরন",           "MemberTypeId",   "EmployeeType",          sortOrder: 122),
        Coded("motherOrganization","Mother Org",     "মাতৃ সংস্থা",         "MotherOrganizationId", "MotherOrg",       sortOrder: 123),
        Coded("motherUnit",      "Mother Unit",      "মাতৃ ইউনিট",          "MotherUnitId",   null,                    sortOrder: 124),
        Coded("gender",          "Gender",           "লিঙ্গ",               "GenderId",       "Gender",                sortOrder: 125),
        Coded("rabUnit",         "RAB Unit",         "র‍্যাব ইউনিট",        "RABUnitId",      "RABUNIT",               sortOrder: 126),
        Coded("officerType",     "Officer Type",     "অফিসার ধরণ",          "OfficerTypeId",  "OfficerType",           sortOrder: 127),
        Date( "joiningInRab",    "RAB Joining Date", "র‍্যাবে যোগদানের তারিখ","JoiningDate",   sortOrder: 130),
        Date( "dateOfCommission","Commission Date",  "কমিশন তারিখ",         "DateOfCommission", sortOrder: 131),
        Plain("postingStatus",   "Posting Status",   "নিয়োগ অবস্থা",        "PostingStatus",  sortOrder: 132),
        Date( "dob",             "Date of Birth",    "জন্ম তারিখ",          "DOB",            sortOrder: 140),
        Coded("religion",        "Religion",         "ধর্ম",               "ReligionId",     "Religion",  sortOrder: 141, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",      "রক্তের গ্রুপ",        "BloodGroup",     sortOrder: 142),
        Coded("maritalStatus",   "Marital Status",   "বৈবাহিক অবস্থা",      "MaritalStatusId","MaritalStatus", sortOrder: 143, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",           "মোবাইল",             "MobileNo",       sortOrder: 144),
        Plain("email",           "Email",            "ইমেইল",              "Email",          sortOrder: 145),

        // Award / Professional Qualification / RAB Unit hierarchy (from base view, SELECT b.*).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 146, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 147, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 148, hasBN: true),

        // Filter-only: "employees whose ArmyRank equivalence matches the picked
        // RAB-rank tier(s)". Mirrors the base registry's field of the same key —
        // resolved server-side as an EXISTS against RankEquivalent.
        new()
        {
            FieldKey = "rabRankEquivalent",
            DisplayLabel = "RAB Rank (any match)",
            DisplayLabelBN = "র‍্যাব পদবি",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RabRankEquivalentMatchId",  // sentinel — switched on in ApplyLeaveCriterion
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
