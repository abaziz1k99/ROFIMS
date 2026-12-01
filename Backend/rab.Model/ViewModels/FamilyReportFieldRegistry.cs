using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic family-occupation report. Parallel to
/// <see cref="ReportFieldRegistry"/> but targets <c>vw_DynamicReportFamilyMember</c>:
/// one row per family member joined to the full employee record.
///
/// Adds the family-specific fields (family member name, relation,
/// occupation, occupation details) on top of the same service / personal
/// fields the employee registry exposes. Field keys for shared fields are
/// IDENTICAL to <see cref="ReportFieldRegistry"/> so the frontend can use
/// the same plainColumnPropertyMap when both reports overlap.
/// </summary>
public static class FamilyReportFieldRegistry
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

        // ── Family-specific (defining columns of this report) ────────────
        Plain("familyMemberName",   "Family Member Name", "পরিবারের সদস্যের নাম", "FamilyMemberName", defaultVisible: true,  sortOrder: 30, group: "Family", hasBN: true, hasBNProp: "FamilyMemberNameBN"),
        Coded("relation",           "Relation",           "সম্পর্ক",              "RelationId",       "Relationship",       defaultVisible: true, sortOrder: 31, displayProp: "Relation"),
        Coded("occupation",         "Occupation",         "পেশা",                "OccupationId",     "Occupation",         defaultVisible: true, sortOrder: 32, displayProp: "Occupation"),
        Plain("occupationDetails",  "Occupation Details", "পেশার বিবরণ",          "OccupationDetails",defaultVisible: true,  sortOrder: 33, group: "Family"),
        Plain("familyMemberNID",    "Family NID",         "পরিবার এনআইডি",        "FamilyMemberNID",   sortOrder: 34, group: "Family"),
        Plain("familyMemberMobile", "Family Mobile",      "পরিবার মোবাইল",        "FamilyMemberMobile",sortOrder: 35, group: "Family"),
        Plain("familyMemberEmail",  "Family Email",       "পরিবার ইমেইল",         "FamilyMemberEmail", sortOrder: 36, group: "Family"),
        Date( "familyMemberDOB",    "Family DOB",         "পরিবার জন্ম তারিখ",    "FamilyMemberDOB",   sortOrder: 37, group: "Family"),

        // ── Service / posting fields (mirror ReportFieldRegistry) ────────
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                defaultVisible: true,  sortOrder: 40),
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            sortOrder: 41),
        Plain("nameEnglish",     "Name (English)",    "নাম (ইংরেজি)",       "NameEnglish",          sortOrder: 42),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 43),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 44),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 50),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 51),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 52),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             sortOrder: 53),
        Coded("armyRank",        "Rank",              "র‍্যাঙ্ক",          "ArmyRankId",           "MotherOrgRank",         sortOrder: 54),
        new() { FieldKey = "rabRank", DisplayLabel = "RAB Rank", DisplayLabelBN = "র‍্যাব র‍্যাঙ্ক", FieldType = ReportFieldType.Text, EntityProperty = "RabRank", DisplayProperty = "RabRank", DisplayPropertyBN = "RabRankBN", Group = "Service", RenderHint = "Plain", DefaultVisible = false, SortOrder = 54 },
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 sortOrder: 55),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 sortOrder: 56),
        Plain("tradeRemarks",    "Trade Remarks",     "ট্রেড মন্তব্য",      "TradeRemarks",         sortOrder: 57),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 58),
        Coded("motherUnit",      "Last Unit",         "শেষ ইউনিট",          "MotherUnitId",         null,                    sortOrder: 59),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 70),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 71),
        Date( "joiningDate",     "Joining Date",      "যোগদান তারিখ",        "JoiningDate",          sortOrder: 72),
        Date( "rabServiceFrom",  "RAB Joining Date",  "র‍্যাবে যোগদান তারিখ", "RABServiceFrom",       sortOrder: 73),
        Date( "rabServiceTo",    "RAB End Date",      "র‍্যাব শেষ তারিখ",    "RABServiceTo",         sortOrder: 74),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 75),

        // ── Personal fields ──────────────────────────────────────────────
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),

        // Award / Professional Qualification / RAB Unit hierarchy (resolved in the view).
        Plain("awards",                  "Gallantry Awards",          "বীরত্বসূচক পদক",   "Awards",            sortOrder: 106, hasBN: true),
        Plain("professionalQualification","Professional Qualification","পেশাগত যোগ্যতা",   "ProfessionalQualification", sortOrder: 107, hasBN: true),
        Plain("rabUnitHierarchy",        "RAB Unit",                  "র‍্যাব ইউনিট",      "RABUnitHierarchy", sortOrder: 108, hasBN: true),
    };

    // Plain fields project the same column they filter on. Same recipe as ReportFieldRegistry.Plain.
    private static ReportFieldDefinition Plain(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999,
        string group = null, bool hasBN = false, string hasBNProp = null)
    {
        var resolvedGroup = group
            ?? (key == "dob" || key == "bloodGroup" || key == "mobileNo"
                || key == "email" || key == "religion" || key == "maritalStatus"
                    ? "Personal" : "Service");
        return new ReportFieldDefinition
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            DisplayPropertyBN = hasBN ? (hasBNProp ?? entityProp + "BN") : null,
            Group = resolvedGroup,
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };
    }

    // Coded fields filter on the FK Id, project the resolved name. Same recipe.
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
            Group = key == "relation" || key == "occupation" ? "Family"
                  : key == "religion" || key == "maritalStatus" ? "Personal" : "Service",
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
            Group = group ?? (key == "dob" || key == "familyMemberDOB" ? "Personal" : "Service"),
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    public static List<ReportFieldDefinition> GetAllFields() => AllFields.ToList();

    public static ReportFieldDefinition GetField(string fieldKey) =>
        AllFields.FirstOrDefault(f => f.FieldKey == fieldKey);

    public static IEnumerable<ReportFieldDefinition> GetDefaultVisible() =>
        AllFields.Where(f => f.DefaultVisible).OrderBy(f => f.SortOrder);
}
