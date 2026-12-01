using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.EmployeeImport;

internal enum ColKind { Text, Date, Lookup, RftsStatus, Fixed }

/// <summary>One column in the bulk-import "Data" sheet. Shared by the template builder and the importer so they stay in sync.</summary>
internal sealed class ImportColumn
{
    public string Header { get; init; }
    public ColKind Kind { get; init; }
    public bool Required { get; init; }
    /// <summary>Key into the lookups dictionary (for Kind == Lookup).</summary>
    public string LookupKey { get; init; }
    /// <summary>Allowed values for Kind == Fixed.</summary>
    public string[] FixedValues { get; init; }
    public string Note { get; init; }
}

/// <summary>
/// Canonical column list + lookup builders for the bulk employee import.
/// Column headers are matched by name on import, so the physical column order
/// in the uploaded file may differ from the template.
/// </summary>
internal static class EmployeeImportSchema
{
    // ---- Header constants (single source of truth) ----
    public const string FullNameEN = "Full Name (English)*";
    public const string FullNameBN = "Full Name (Bangla)";
    public const string ServiceId = "Service ID*";
    public const string RABID = "RAB ID";
    public const string NID = "NID";
    public const string MotherOrg = "Mother Organization";
    public const string MotherUnit = "Last Mother Unit";
    public const string MemberType = "Member Type";
    public const string OfficerType = "Officer Type";
    public const string Appointment = "Appointment";
    public const string Rank = "Rank";
    public const string Branch = "Branch (Corps)";
    public const string Trade = "Trade";
    public const string Gender = "Gender";
    public const string MaritalStatus = "Marital Status";
    public const string Prefix = "Prefix";
    public const string Batch = "Batch";
    public const string JoiningDate = "Joining Date (dd-mm-yyyy)";
    public const string RFTSCompleted = "Is RFTS Completed";

    // ---- Service block ----
    public const string RabUnit = "Service: RAB Unit";
    public const string RabWing = "Service: Wing";
    public const string RabBranch = "Service: Branch";
    public const string RabSubBranch = "Service: Sub Branch";
    public const string RabSection = "Service: Section";
    public const string RabSubSection = "Service: Sub Section";
    public const string ServiceFrom = "Service: From (dd-mm-yyyy)";
    public const string ServiceTo = "Service: To (dd-mm-yyyy)";
    public const string PostingAuth = "Service: Posting Authority";
    public const string Remarks = "Service: Remarks";

    // ---- Lookup keys ----
    public const string LK_MotherOrg = "MotherOrg";
    public const string LK_MotherUnit = "MotherUnit";
    public const string LK_RabUnit = "RabUnit";
    public const string LK_RabWing = "RabWing";
    public const string LK_RabBranch = "RabBranch";
    public const string LK_RabSubBranch = "RabSubBranch";
    public const string LK_RabSection = "RabSection";
    public const string LK_RabSubSection = "RabSubSection";
    public const string LK_Trade = "Trade";

    public static IReadOnlyList<ImportColumn> Columns { get; } = new List<ImportColumn>
    {
        new() { Header = FullNameEN, Kind = ColKind.Text, Required = true },
        new() { Header = FullNameBN, Kind = ColKind.Text },
        new() { Header = ServiceId, Kind = ColKind.Text, Required = true, Note = "Unique together with RAB ID." },
        new() { Header = RABID, Kind = ColKind.Text, Note = "Unique together with Service ID. May be left blank." },
        new() { Header = NID, Kind = ColKind.Text },
        new() { Header = MotherOrg, Kind = ColKind.Lookup, LookupKey = LK_MotherOrg },
        new() { Header = MotherUnit, Kind = ColKind.Lookup, LookupKey = LK_MotherUnit, Note = "Depends on Mother Organization." },
        new() { Header = MemberType, Kind = ColKind.Lookup, LookupKey = "EmployeeType" },
        new() { Header = OfficerType, Kind = ColKind.Lookup, LookupKey = "OfficerType", Note = "Depends on Mother Organization + Member Type." },
        new() { Header = Appointment, Kind = ColKind.Lookup, LookupKey = "AppointmentCategory" },
        new() { Header = Rank, Kind = ColKind.Lookup, LookupKey = "MotherOrgRank", Note = "Depends on Mother Organization + Member Type." },
        new() { Header = Branch, Kind = ColKind.Lookup, LookupKey = "Corps", Note = "Depends on Mother Organization." },
        new() { Header = Trade, Kind = ColKind.Lookup, LookupKey = LK_Trade, Note = "Depends on Branch (Corps)." },
        new() { Header = Gender, Kind = ColKind.Lookup, LookupKey = "Gender" },
        new() { Header = MaritalStatus, Kind = ColKind.Lookup, LookupKey = "MaritalStatus" },
        new() { Header = Prefix, Kind = ColKind.Lookup, LookupKey = "Prefix", Note = "Depends on Mother Organization." },
        new() { Header = Batch, Kind = ColKind.Lookup, LookupKey = "Batch", Note = "Depends on Mother Organization." },
        new() { Header = JoiningDate, Kind = ColKind.Date },
        new() { Header = RFTSCompleted, Kind = ColKind.RftsStatus, Note = "Yes, No, or Not Applicable. Blank = not set." },

        new() { Header = RabUnit, Kind = ColKind.Lookup, LookupKey = LK_RabUnit },
        new() { Header = RabWing, Kind = ColKind.Lookup, LookupKey = LK_RabWing, Note = "Depends on RAB Unit." },
        new() { Header = RabBranch, Kind = ColKind.Lookup, LookupKey = LK_RabBranch, Note = "Depends on Wing." },
        new() { Header = RabSubBranch, Kind = ColKind.Lookup, LookupKey = LK_RabSubBranch, Note = "Depends on Branch." },
        new() { Header = RabSection, Kind = ColKind.Lookup, LookupKey = LK_RabSection, Note = "Depends on Sub Branch." },
        new() { Header = RabSubSection, Kind = ColKind.Lookup, LookupKey = LK_RabSubSection, Note = "Depends on Section." },
        new() { Header = ServiceFrom, Kind = ColKind.Date },
        new() { Header = ServiceTo, Kind = ColKind.Date },
        new() { Header = PostingAuth, Kind = ColKind.Text },
        new() { Header = Remarks, Kind = ColKind.Text },
    };

    /// <summary>
    /// One dropdown option. <see cref="Name"/> is the bare CodeValueEN/OrgNameEN;
    /// <see cref="Label"/> is what the Excel cell shows ("Name [id]"). <see cref="OwnerIds"/>
    /// are the parent ids this option belongs to, in the same order as the key's
    /// <see cref="CascadeParents"/> entry (empty for flat/root lists). Cascading already
    /// narrows by parent, so the label no longer needs a parent-name qualifier.
    /// </summary>
    public sealed record LookupItem(int Id, string Name, IReadOnlyList<int> OwnerIds, string Label);

    /// <summary>
    /// Cascading (dependent) dropdowns: lookup key -> the ordered headers it depends on.
    /// A child option is shown only when its OwnerIds match the selected parent cells'
    /// ids (in order). Officer Type and Rank depend on BOTH Mother Org and Member Type.
    /// </summary>
    public static readonly Dictionary<string, string[]> CascadeParents = new()
    {
        [LK_MotherUnit] = new[] { MotherOrg },
        ["OfficerType"] = new[] { MotherOrg, MemberType },
        ["MotherOrgRank"] = new[] { MotherOrg, MemberType },
        ["Prefix"] = new[] { MotherOrg },
        ["Corps"] = new[] { MotherOrg },
        ["Batch"] = new[] { MotherOrg },
        [LK_Trade] = new[] { Branch },
        [LK_RabWing] = new[] { RabUnit },
        [LK_RabBranch] = new[] { RabWing },
        [LK_RabSubBranch] = new[] { RabBranch },
        [LK_RabSection] = new[] { RabSubBranch },
        [LK_RabSubSection] = new[] { RabSection },
    };

    /// <summary>Builds every dropdown list keyed by LookupKey, with per-option parent ids for cascading.</summary>
    public static Dictionary<string, List<LookupItem>> BuildLookups(Entity db)
    {
        var result = new Dictionary<string, List<LookupItem>>();
        LookupItem Item(int id, string name, params int[] owners) => new(id, name, owners, $"{name} [{id}]");

        // --- Mother organizations (roots) and units (children, scoped to their org) ---
        var orgs = db.MotherOrg.AsNoTracking()
            .Where(o => o.Status == true)
            .Select(o => new { o.OrgId, o.OrgNameEN, o.ParentOrg })
            .ToList();
        result[LK_MotherOrg] = orgs.Where(o => o.ParentOrg == null || o.ParentOrg == 0)
            .OrderBy(o => o.OrgNameEN)
            .Select(o => Item(o.OrgId, o.OrgNameEN)).ToList();
        result[LK_MotherUnit] = orgs.Where(o => o.ParentOrg != null && o.ParentOrg != 0)
            .OrderBy(o => o.OrgNameEN)
            .Select(o => Item(o.OrgId, o.OrgNameEN, o.ParentOrg.Value)).ToList();

        var codes = db.CommonCode.AsNoTracking()
            .Where(c => c.Status)
            .Select(c => new { c.CodeId, c.CodeType, c.CodeValueEN, c.ParentCodeId, c.OrgId })
            .ToList();

        // --- Flat (global) typed lists ---
        foreach (var type in new[] { "EmployeeType", "AppointmentCategory", "Gender", "MaritalStatus" })
            result[type] = codes.Where(c => c.CodeType == type)
                .OrderBy(c => c.CodeValueEN).Select(c => Item(c.CodeId, c.CodeValueEN)).ToList();

        // --- Org-scoped lists (parent = Mother Org via CommonCode.OrgId) ---
        foreach (var type in new[] { "Prefix", "Corps", "Batch" })
            result[type] = codes.Where(c => c.CodeType == type)
                .OrderBy(c => c.CodeValueEN).Select(c => Item(c.CodeId, c.CodeValueEN, c.OrgId)).ToList();

        // --- Org + Member-Type scoped (OrgId + ParentCodeId=member type) ---
        foreach (var type in new[] { "OfficerType", "MotherOrgRank" })
            result[type] = codes.Where(c => c.CodeType == type && c.ParentCodeId != null)
                .OrderBy(c => c.CodeValueEN)
                .Select(c => Item(c.CodeId, c.CodeValueEN, c.OrgId, c.ParentCodeId.Value)).ToList();

        // --- Trade: children of Corps (parent = the chosen Branch/Corps) ---
        var corpsIds = codes.Where(c => c.CodeType == "Corps").Select(c => c.CodeId).ToHashSet();
        result[LK_Trade] = codes.Where(c => c.ParentCodeId != null && corpsIds.Contains(c.ParentCodeId.Value))
            .OrderBy(c => c.CodeValueEN)
            .Select(c => Item(c.CodeId, c.CodeValueEN, c.ParentCodeId.Value)).ToList();

        // --- RAB hierarchy: unit -> wing -> branch -> sub branch -> section -> sub section ---
        List<LookupItem> ChildrenOf(HashSet<int> parentIds) => codes
            .Where(c => c.ParentCodeId != null && parentIds.Contains(c.ParentCodeId.Value))
            .OrderBy(c => c.CodeValueEN)
            .Select(c => Item(c.CodeId, c.CodeValueEN, c.ParentCodeId.Value)).ToList();

        var rabUnits = codes.Where(c => c.CodeType == "RabUnit")
            .OrderBy(c => c.CodeValueEN).Select(c => Item(c.CodeId, c.CodeValueEN)).ToList();
        result[LK_RabUnit] = rabUnits;
        var wings = ChildrenOf(rabUnits.Select(x => x.Id).ToHashSet());
        result[LK_RabWing] = wings;
        var branches = ChildrenOf(wings.Select(x => x.Id).ToHashSet());
        result[LK_RabBranch] = branches;
        var subBranches = ChildrenOf(branches.Select(x => x.Id).ToHashSet());
        result[LK_RabSubBranch] = subBranches;
        var sections = ChildrenOf(subBranches.Select(x => x.Id).ToHashSet());
        result[LK_RabSection] = sections;
        var subSections = ChildrenOf(sections.Select(x => x.Id).ToHashSet());
        result[LK_RabSubSection] = subSections;

        return result;
    }
}
