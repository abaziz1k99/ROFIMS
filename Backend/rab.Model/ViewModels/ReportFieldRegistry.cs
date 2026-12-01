using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

/// <summary>
/// Field catalog for the dynamic employee report. Mirrors the pattern of
/// <see cref="SearchFieldRegistry"/> (typed registry of available fields)
/// but maps to <c>vw_DynamicReportEmployee</c> columns — the dynamic report
/// runs against a different view than dynamic-search because it needs
/// address fields (one row per employee × address).
///
/// The registry serves three purposes:
///   1. Source-of-truth for the frontend's column picker + filter builder.
///   2. Whitelist for filter clauses on the backend — only fields listed
///      here can be filtered, preventing arbitrary EF property access.
///   3. Marks composite virtual columns (<c>personnel</c>, <c>address</c>)
///      so the frontend renderer knows to draw them as the multi-line
///      cells used by the existing address-location report.
/// </summary>
public static class ReportFieldRegistry
{
    private static readonly List<ReportFieldDefinition> AllFields = new()
    {
        // ── Composite virtual columns ─────────────────────────────────────
        // These don't map to a single column; the frontend renders them as
        // multi-line cells using the listed UnderlyingFields. The backend
        // always projects the underlying flat fields so the composite renders
        // correctly regardless of which atomic columns the user also picked.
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
            FieldKey = "address",
            DisplayLabel = "Address",
            DisplayLabelBN = "ঠিকানা",
            FieldType = ReportFieldType.Composite,
            Group = "Composite",
            RenderHint = "AddressComposite",
            UnderlyingFields = new[] {
                "division", "divisionBN",
                "district", "districtBN",
                "upazila", "upazilaBN",
                "postOffice", "postOfficeBN",
                "houseRoad", "addressAreaEN", "addressAreaBN", "postCode",
            },
            DefaultVisible = true,
            SortOrder = 60,
        },

        // ── Synthetic columns ─────────────────────────────────────────────
        // SER is a row-index column the frontend computes (first + rowIndex + 1)
        // — it doesn't project from the DB and can't be filtered.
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

        // ── Service / Posting fields ──────────────────────────────────────
        Plain("rabId",           "RAB ID",            "র‍্যাব আইডি",        "RABID",                defaultVisible: true,  sortOrder: 30),
        Plain("serviceId",       "Service ID",        "সার্ভিস আইডি",       "ServiceId",            sortOrder: 31),
        Plain("nameEnglish",     "Name (English)",    "নাম (ইংরেজি)",       "NameEnglish",          sortOrder: 32),
        Plain("nameBangla",      "Name (Bangla)",     "নাম (বাংলা)",        "NameBangla",           sortOrder: 33),
        Plain("nid",             "NID",               "এনআইডি",            "NID",                  sortOrder: 34),
        Plain("locationType",    "Address Type",      "ঠিকানার ধরন",         "LocationType",         defaultVisible: true,  sortOrder: 40),
        Coded("prefix",          "Prefix",            "প্রিফিক্স",          "PrefixId",             "Prefix",                sortOrder: 50),
        Coded("appointment",     "Appointment",       "নিয়োগ",             "AppointmentId",        "AppointmentCategory",   sortOrder: 51),
        Coded("memberType",      "Member Type",       "সদস্য ধরন",          "MemberTypeId",         "EmployeeType",          sortOrder: 52),
        Coded("motherOrganization","Mother Org",      "মাতৃ সংস্থা",        "MotherOrganizationId", "MotherOrg",             sortOrder: 53),
        Coded("armyRank",        "Rank",              "র‍্যাঙ্ক",          "ArmyRankId",           "MotherOrgRank",         sortOrder: 54),
        Plain("rabRank",         "RAB Rank",          "র‍্যাব র‍্যাঙ্ক",    "RabRank",              sortOrder: 54, hasBN: true),
        Coded("corps",           "Corps",             "কোর",               "CorpsId",              "Corps",                 sortOrder: 55),
        Coded("trade",           "Trade",             "ট্রেড",             "TradeId",              "Trade",                 sortOrder: 56),
        Plain("tradeRemarks",    "Trade Remarks",     "ট্রেড মন্তব্য",      "TradeRemarks",         sortOrder: 57),
        Coded("gender",          "Gender",            "লিঙ্গ",             "GenderId",             "Gender",                sortOrder: 58),
        Coded("motherUnit",      "Last Unit",         "শেষ ইউনিট",          "MotherUnitId",         null,                    sortOrder: 59),
        Coded("rabUnit",         "RAB Unit",          "র‍্যাব ইউনিট",       "RABUnitId",            "RABUNIT",               sortOrder: 70),
        // Full RAB org-tree placement (Battalion > Wing > Branch > Sub-Branch >
        // Section > Sub-Section), projection-only — composed in the base view.
        Plain("rabUnitHierarchy","RAB Unit (Full Placement)", "র‍্যাব ইউনিট (পূর্ণ)", "RABUnitHierarchy", sortOrder: 70, hasBN: true),
        // Gallantry Awards / Decorations — comma-joined labels (projection-only).
        Plain("awards",          "Gallantry Awards",  "বীরত্বসূচক পদক",      "Awards",               sortOrder: 79, hasBN: true),
        Date( "dateOfCommission","Commission Date",   "কমিশন তারিখ",         "DateOfCommission",     sortOrder: 71),
        Date( "joiningDate",     "Joining Date",      "যোগদান তারিখ",        "JoiningDate",          sortOrder: 72),
        Date( "rabServiceFrom",  "RAB Joining Date",  "র‍্যাবে যোগদান তারিখ", "RABServiceFrom",       sortOrder: 73),
        Date( "rabServiceTo",    "RAB End Date",      "র‍্যাব শেষ তারিখ",    "RABServiceTo",         sortOrder: 74),
        Plain("postingStatus",   "Posting Status",    "নিয়োগ অবস্থা",       "PostingStatus",        sortOrder: 75),
        // Officer Type lives on EmployeeInfo as a CommonCode FK; the dynamic
        // view projects the resolved name as `OfficerType` and the BN mirror
        // as `OfficerTypeBN`. Used by employee-reports/OfficerType.
        Coded("officerType",     "Officer Type",      "অফিসার ধরণ",         "OfficerTypeId",        "OfficerType",           sortOrder: 76),
        // Filter-only: the batch selected during basic member entry. Query
        // EmployeeInfo directly so existing report views need no schema update.
        new ReportFieldDefinition
        {
            FieldKey = "batch",
            DisplayLabel = "Batch",
            DisplayLabelBN = "ব্যাচ",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EmployeeBatchMatchId",
            DisplayProperty = null,
            CodeType = "Batch",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9108,
        },
        // RAB Wing — child of RAB Unit in the CommonCode tree. Used by
        // employee-reports/MemberTypeServing for "by unit & wing" filtering.
        Coded("rabWing",         "RAB Wing",          "র‍্যাব উইং",         "RABWingId",            "RabWing",               sortOrder: 70, displayProp: "RABWing"),
        // PersonalInfo.PersonalQualification / ProfessionalQualification are
        // multi-select: a CSV of CommonCode ids. The ...Id column carries the
        // raw CSV (filter does ',' padded membership match), the unsuffixed
        // column carries the comma-joined labels. Used by employee-reports/
        // PersonalQualification + ProfessionalQualification.
        Coded("personalQualification",     "Personal Qualification",     "ব্যক্তিগত যোগ্যতা", "PersonalQualificationId",     "PersonalQualification",     sortOrder: 77),
        Coded("professionalQualification", "Professional Qualification", "পেশাগত যোগ্যতা",   "ProfessionalQualificationId", "ProfessionalQualification", sortOrder: 78),

        // Filter-only: cascading org-tree node (Unit / Wing / Branch /
        // Sub-Branch / Section / Sub-Section). The frontend's cascading
        // dropdown emits the DEEPEST selected CommonCode node id; we match it
        // against whichever of the six placement columns it belongs to. Node
        // ids are globally unique in CommonCode, so matching across all six
        // columns is exact (only the column of the node's own level can equal
        // it). Used by employee-reports/MemberAppointment. No projection.
        new ReportFieldDefinition
        {
            FieldKey = "rabOrgNode",
            DisplayLabel = "RAB Org Node",
            DisplayLabelBN = "র‍্যাব অর্গ নোড",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "RABOrgNodeAny",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9104,
        },

        // Filter-only: "employees whose ArmyRank equivalence matches the
        // picked RAB-rank tier". RAB Rank is a universal tier name; the
        // RankEquivalent table maps it to multiple per-org MotherOrgRanks.
        // Resolved server-side as an EXISTS — no extra column on the view.
        // Used by employee-reports/RabRank.
        new ReportFieldDefinition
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

        // Filter-only: "employees with special qualification X in their CSV".
        // EmployeeInfo.SpecialQualifications stores a CSV of CommonCode CodeIds
        // (e.g. "12,45,78"). Match via padded LIKE so "1" doesn't match "12".
        // Used by employee-reports/SpecialQualification.
        new ReportFieldDefinition
        {
            FieldKey = "specialQualificationMatch",
            DisplayLabel = "Special Qualification (any match)",
            DisplayLabelBN = "বিশেষ যোগ্যতা",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "SpecialQualificationMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9102,
        },

        // Filter-only: "employees who hold gallantry award / decoration X".
        // PersonalInfo.Awards stores a CSV of CommonCode CodeIds (CodeType
        // 'Decoration'); the base view passes it through as AwardsCodeIds and the
        // filter does a ',' padded membership match (single) or an OR-chain of
        // padded matches (multi-select). Used by employee-reports/Decoration.
        new ReportFieldDefinition
        {
            FieldKey = "decorationMatch",
            DisplayLabel = "Gallantry Award (any match)",
            DisplayLabelBN = "বীরত্বসূচক পদক",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "AwardsMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            CodeType = "Decoration",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9107,
        },

        // Filter-only: "employees who have completed course X (any time)".
        // Resolved server-side as a CourseInfo subquery — no column on the
        // base view, no row-multiplication, no OUTER APPLY. Used by
        // employee-reports/Course to filter the roster by a picked course.
        new ReportFieldDefinition
        {
            FieldKey = "courseAnyMatch",
            DisplayLabel = "Course (any match)",
            DisplayLabelBN = "কোর্স",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "CourseAnyMatchId",   // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,                 // no projection
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9100,
        },

        // Filter-only: "employees who have completed exam/qualification X".
        // Same pattern as courseAnyMatch — EducationInfo subquery, no column
        // on the base view. Used by employee-reports/Education to filter
        // the roster by a picked higher-education qualification.
        new ReportFieldDefinition
        {
            FieldKey = "educationAnyMatch",
            DisplayLabel = "Education (any match)",
            DisplayLabelBN = "শিক্ষা",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EducationAnyMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9101,
        },

        // Filter-only: "employees who have studied subject X". Same
        // EducationInfo EXISTS pattern as educationAnyMatch, but matches on
        // SubjectName. Used by employee-reports/Education's Subject filter.
        new ReportFieldDefinition
        {
            FieldKey = "educationSubjectMatch",
            DisplayLabel = "Subject (any match)",
            DisplayLabelBN = "বিষয়",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EducationSubjectMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            CodeType = "EducationSubject",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9102,
        },

        // Filter-only: "employees whose education was at board/university type
        // X". Same EducationInfo EXISTS pattern, matching on InstituteType.
        new ReportFieldDefinition
        {
            FieldKey = "educationBoardMatch",
            DisplayLabel = "Board/University Type (any match)",
            DisplayLabelBN = "বোর্ড/বিশ্ববিদ্যালয়ের ধরন",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EducationBoardMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            CodeType = "EducationInstitutionType",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9103,
        },

        // Filter-only: "employees who studied at institution X". Same
        // EducationInfo EXISTS pattern, matching on InstituteName.
        new ReportFieldDefinition
        {
            FieldKey = "educationInstitutionMatch",
            DisplayLabel = "Institution Name (any match)",
            DisplayLabelBN = "প্রতিষ্ঠানের নাম",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EducationInstitutionMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            CodeType = "EducationInstitution",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9104,
        },

        // Filter-only: "employees whose education was in department/group X".
        // Same EducationInfo EXISTS pattern, matching on DepartmentName.
        new ReportFieldDefinition
        {
            FieldKey = "educationDepartmentMatch",
            DisplayLabel = "Department/Group (any match)",
            DisplayLabelBN = "বিভাগ/গ্রুপ",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = "EducationDepartmentMatchId",  // sentinel — switched on in ApplyEmployeeBaseCriterion
            DisplayProperty = null,
            CodeType = "EducationalDepartment",
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9105,
        },

        // Projection-only: each employee's actual studied subjects, aggregated
        // (comma-joined) across all their EducationInfo records. NOT a filter
        // and NOT a column on the shared base view — it is filled by a
        // dedicated post-paging enrichment query in the repository that runs
        // ONLY when this column is requested (i.e. only the Education report),
        // so other employee-overview reports pay nothing for it.
        new ReportFieldDefinition
        {
            FieldKey = "educationSubjects",
            DisplayLabel = "Subject",
            DisplayLabelBN = "বিষয়",
            FieldType = ReportFieldType.ExactId,
            EntityProperty = null,   // not on the base view — enrichment fills it
            DisplayProperty = null,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false,
            SortOrder = 9106,
        },

        // ── Address fields (Geographic + ownership) ──────────────────────
        // These are projected by the view (one row per employee × address).
        // The cascading dropdown UX (Division → District → Upazila → Post
        // Office) is a frontend concern; the registry just declares each
        // axis as a filterable CommonCode-coded field.
        Coded("division",        "Division",          "বিভাগ",             "DivisionId",           "Division",              sortOrder: 80),
        Coded("district",        "District",          "জেলা",              "DistrictId",           "District",              sortOrder: 81),
        Coded("upazila",         "Upazila",           "উপজেলা",            "UpazilaId",            "Upazila",               sortOrder: 82),
        Coded("postOffice",      "Post Office",       "ডাকঘর",             "PostOfficeId",         "PostOffice",            sortOrder: 83),

        // Address Owner — view column resolves to "Self" / "নিজ" or the
        // relationship name. Renders as a plain text cell; filtering uses
        // the special top-level AddressOwnerFilter request slot.
        Plain("addressOwner",    "Address Owner",     "ঠিকানার মালিক",      "AddressOwner",         sortOrder: 84, hasBN: true),

        // Address atomic components — used by the `address` composite for its
        // second line (P.O. + house/road · area · postcode). Marked as
        // Internal group so the picker UI can hide them as standalone options
        // (they're only meaningful when bundled into the composite).
        Internal("houseRoad",      "House / Road",      "বাসা / রাস্তা",   "HouseRoad"),
        Internal("addressAreaEN",  "Area (EN)",         "এলাকা (ইংরেজি)",  "AddressAreaEN"),
        Internal("addressAreaBN",  "Area (BN)",         "এলাকা (বাংলা)",   "AddressAreaBN"),
        Internal("postCode",       "Post Code",         "পোস্ট কোড",        "PostCode"),

        // Status — raw EmployeeInfo.PostingStatus passthrough (Servings /
        // ExMember / Supernumerary / Pending / PendingForJoining). Frontend
        // maps to localized labels via its memberStatusDisplayMap.
        Plain("status",          "Status",            "অবস্থা",             "PostingStatus",        sortOrder: 85),

        // ── Personal fields ───────────────────────────────────────────────
        Date( "dob",             "Date of Birth",     "জন্ম তারিখ",         "DOB",                  sortOrder: 100),
        Coded("religion",        "Religion",          "ধর্ম",              "ReligionId",           "Religion",              sortOrder: 101, displayProp: "ReligionName", hasBN: false),
        Plain("bloodGroup",      "Blood Group",       "রক্তের গ্রুপ",       "BloodGroup",           sortOrder: 102),
        Coded("maritalStatus",   "Marital Status",    "বৈবাহিক অবস্থা",     "MaritalStatusId",      "MaritalStatus",         sortOrder: 103, displayProp: "MaritalStatusName", hasBN: false),
        Plain("mobileNo",        "Mobile",            "মোবাইল",            "MobileNo",             sortOrder: 104),
        Plain("email",           "Email",             "ইমেইল",             "Email",                sortOrder: 105),
    };

    // ── Helper factories for terse field definitions ──────────────────────
    // Plain fields project the same column they filter on. Pass hasBN=true
    // for fields the view also exposes a `{prop}BN` counterpart for (e.g.
    // AddressOwner / AddressOwnerBN).
    private static ReportFieldDefinition Plain(
        string key, string en, string bn, string entityProp,
        bool defaultVisible = false, int sortOrder = 999, bool hasBN = false) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,  // same column for filter + display
            DisplayPropertyBN = hasBN ? entityProp + "BN" : null,
            Group = key.StartsWith("dob") || key == "bloodGroup" || key == "mobileNo"
                    || key == "email" || key == "religion" || key == "maritalStatus"
                ? "Personal" : "Service",
            RenderHint = "Plain",
            DefaultVisible = defaultVisible, SortOrder = sortOrder,
        };

    // Coded fields filter on the FK Id but project the resolved name column.
    // By default DisplayProperty drops the "Id" suffix from EntityProperty
    // ("ArmyRankId" → "ArmyRank") and DisplayPropertyBN appends "BN"
    // ("ArmyRankBN"). Pass `displayProp` to override for fields that don't
    // follow the convention (e.g. Religion → "ReligionName", no BN).
    private static ReportFieldDefinition Coded(
        string key, string en, string bn, string entityProp, string codeType,
        bool defaultVisible = false, int sortOrder = 999,
        string displayProp = null, bool hasBN = true) {
        var defaultDisplay = entityProp != null && entityProp.EndsWith("Id")
            ? entityProp.Substring(0, entityProp.Length - 2)
            : entityProp;
        var display = displayProp ?? defaultDisplay;
        return new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.ExactId,
            EntityProperty = entityProp,            // FK Id for WHERE
            DisplayProperty = display,              // resolved name for SELECT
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

    /// <summary>Internal-group field — projected when a composite needs it as
    /// an underlying atom, but the picker UI should hide it as a standalone
    /// pickable column (e.g. HouseRoad inside the Address composite).</summary>
    private static ReportFieldDefinition Internal(
        string key, string en, string bn, string entityProp) =>
        new()
        {
            FieldKey = key, DisplayLabel = en, DisplayLabelBN = bn,
            FieldType = ReportFieldType.Text,
            EntityProperty = entityProp,
            DisplayProperty = entityProp,
            Group = "Internal",
            RenderHint = "Plain",
            DefaultVisible = false, SortOrder = 9999,
        };

    public static List<ReportFieldDefinition> GetAllFields() => AllFields.ToList();

    public static ReportFieldDefinition GetField(string fieldKey) =>
        AllFields.FirstOrDefault(f => f.FieldKey == fieldKey);

    public static IEnumerable<ReportFieldDefinition> GetDefaultVisible() =>
        AllFields.Where(f => f.DefaultVisible).OrderBy(f => f.SortOrder);
}

public class ReportFieldDefinition
{
    public string FieldKey { get; set; }
    public string DisplayLabel { get; set; }
    public string DisplayLabelBN { get; set; }
    public ReportFieldType FieldType { get; set; }
    public string Group { get; set; }
    /// <summary>Entity property used for FILTERING — for coded fields this is
    /// the FK Id column (e.g. "ArmyRankId") so WHERE clauses can match on
    /// integers; for plain fields it equals <see cref="DisplayProperty"/>.</summary>
    public string EntityProperty { get; set; }
    /// <summary>Entity property used for PROJECTION (display) — for coded
    /// fields this is the resolved name column (e.g. "ArmyRank"); for plain
    /// fields it equals <see cref="EntityProperty"/>. When null, defaults to
    /// <see cref="EntityProperty"/>.</summary>
    public string DisplayProperty { get; set; }
    /// <summary>Optional BN name column for coded fields the view resolves
    /// bilingually (e.g. "ArmyRankBN"). Emitted as `{fieldKey}BN` on the
    /// response. Null when the view only has EN (e.g. ReligionName).</summary>
    public string DisplayPropertyBN { get; set; }
    public string CodeType { get; set; }
    /// <summary>"Plain" | "PersonnelComposite" | "AddressComposite" | "Serial".</summary>
    public string RenderHint { get; set; } = "Plain";
    /// <summary>For composite columns: atomic field keys that must also be projected.</summary>
    public string[] UnderlyingFields { get; set; }
    public bool DefaultVisible { get; set; }
    public int SortOrder { get; set; }
}

public enum ReportFieldType
{
    Text,
    ExactId,
    DateRange,
    Boolean,
    Composite,
    Synthetic,
}
