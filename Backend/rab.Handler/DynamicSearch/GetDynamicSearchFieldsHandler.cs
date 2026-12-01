using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.DynamicSearch;
using rab.Models;
using ViewModels;

namespace Handler.DynamicSearch;

public class GetDynamicSearchFieldsHandler
    : IRequestHandler<GetDynamicSearchFields, List<SearchFieldDefinition>>
{
    private readonly Entity _db;

    public GetDynamicSearchFieldsHandler(Entity db)
    {
        _db = db;
    }

    // Sentinel "CodeType" values used by registry entries whose options
    // don't come from CommonCode — see registry's mother-org / mother-unit
    // fields. The handler intercepts these and loads from MotherOrg instead.
    private const string MotherOrgSentinel = "__MotherOrg";
    private const string MotherUnitSentinel = "__MotherUnit";

    /// <summary>
    /// Prefix for fields whose DB column stores the CommonCode LABEL
    /// (string) rather than the CodeId (int) — e.g. PersonalInfo.Awards
    /// stores "PPM", EmployeeInfo.SpecialQualifications stores a CSV of
    /// labels. The suffix after the colon is the CommonCode CodeType to
    /// load. Handler emits options with Value = CodeValueEN so the
    /// picked value matches the DB column directly.
    /// </summary>
    private const string StringFromCodePrefix = "__StringFromCode:";

    /// <summary>
    /// Sentinel CodeId for the synthetic "N/A" option emitted when a
    /// CommonCode CodeType has multiple rows labelled N/A (e.g. one per
    /// mother org). The search handler expands -1 back to the full set
    /// of underlying N/A CodeIds via an IN match.
    /// </summary>
    public const int NaSentinelCodeId = -1;

    /// <summary>CodeTypes whose N/A rows get collapsed into the sentinel.</summary>
    private static readonly HashSet<string> NaCollapseCodeTypes = new() { "Corps", "Trade" };

    private static bool IsNaLabel(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return false;
        var t = s.Trim().ToUpperInvariant();
        return t == "N/A" || t == "NA";
    }

    public async Task<List<SearchFieldDefinition>> Handle(
        GetDynamicSearchFields request,
        CancellationToken cancellationToken)
    {
        var fields = SearchFieldRegistry.GetFieldsByCategory(request.Category);

        // Collect CommonCode CodeTypes we need to fetch (excluding the
        // sentinels — those use their own table / projection).
        var codeTypes = fields
            .Where(f => f.FieldType == SearchFieldType.ExactId
                     && !string.IsNullOrEmpty(f.CodeType)
                     && f.CodeType != MotherOrgSentinel
                     && f.CodeType != MotherUnitSentinel
                     && !f.CodeType.StartsWith(StringFromCodePrefix))
            .Select(f => f.CodeType)
            .Distinct()
            .ToList();

        // Same idea, but for fields whose DB column stores the CommonCode
        // LABEL — collect the underlying CodeTypes so we can batch-load
        // their labels next.
        var stringFromCodeTypes = fields
            .Where(f => f.FieldType == SearchFieldType.ExactId
                     && !string.IsNullOrEmpty(f.CodeType)
                     && f.CodeType.StartsWith(StringFromCodePrefix))
            .Select(f => f.CodeType.Substring(StringFromCodePrefix.Length))
            .Distinct()
            .ToList();

        // Batch-load all needed CommonCode options in one query
        Dictionary<string, List<FieldOption>> optionsByCodeType = new();
        if (codeTypes.Count > 0)
        {
            var codes = await _db.CommonCode
                .AsNoTracking()
                .Where(c => codeTypes.Contains(c.CodeType) && c.Status == true)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeType, c.CodeId, c.CodeValueEN })
                .ToListAsync(cancellationToken);

            optionsByCodeType = codes
                .GroupBy(c => c.CodeType)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        // For CodeTypes in the N/A-collapse set (Corps, Trade),
                        // multiple "N/A" rows (one per mother org) collapse
                        // into a single sentinel option. Picking it sends -1
                        // back to the search handler, which expands it to
                        // the full set of underlying N/A CodeIds.
                        if (NaCollapseCodeTypes.Contains(g.Key))
                        {
                            var nonNa = g.Where(c => !IsNaLabel(c.CodeValueEN))
                                         .Select(c => new FieldOption { Label = c.CodeValueEN, Value = c.CodeId })
                                         .ToList();
                            if (g.Any(c => IsNaLabel(c.CodeValueEN)))
                                nonNa.Add(new FieldOption { Label = "N/A", Value = NaSentinelCodeId });
                            return nonNa;
                        }
                        return g.Select(c => new FieldOption { Label = c.CodeValueEN, Value = c.CodeId }).ToList();
                    }
                );
        }

        // Same fetch as above but Value = label (CodeValueEN) so the picked
        // option matches the LABEL stored in the DB string column.
        Dictionary<string, List<FieldOption>> optionsByStringFromCodeType = new();
        if (stringFromCodeTypes.Count > 0)
        {
            var codes = await _db.CommonCode
                .AsNoTracking()
                .Where(c => stringFromCodeTypes.Contains(c.CodeType) && c.Status == true)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeType, c.CodeValueEN })
                .ToListAsync(cancellationToken);

            optionsByStringFromCodeType = codes
                .GroupBy(c => c.CodeType)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => new FieldOption { Label = c.CodeValueEN, Value = c.CodeValueEN }).ToList()
                );
        }

        // MotherOrg-based dropdowns (Mother Organization + Last Unit of
        // Mother Organization). Loaded lazily — only if any field in the
        // category actually requests them. ParentOrg == null = top-level
        // orgs; ParentOrg != null = unit rows hanging off an org.
        List<FieldOption> motherOrgOptions = null;
        List<FieldOption> motherUnitOptions = null;
        var needsMotherOrg = fields.Any(f => f.CodeType == MotherOrgSentinel);
        var needsMotherUnit = fields.Any(f => f.CodeType == MotherUnitSentinel);
        if (needsMotherOrg)
        {
            motherOrgOptions = await _db.MotherOrg
                .AsNoTracking()
                .Where(o => o.ParentOrg == null && o.Status == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.OrgNameEN)
                .Select(o => new FieldOption { Label = o.OrgNameEN, Value = o.OrgId })
                .ToListAsync(cancellationToken);
        }
        if (needsMotherUnit)
        {
            motherUnitOptions = await _db.MotherOrg
                .AsNoTracking()
                .Where(o => o.ParentOrg != null && o.Status == true)
                .OrderBy(o => o.SortOrder)
                .ThenBy(o => o.OrgNameEN)
                .Select(o => new FieldOption { Label = o.OrgNameEN, Value = o.OrgId })
                .ToListAsync(cancellationToken);
        }

        // Populate options on fields
        foreach (var field in fields)
        {
            if (field.FieldType != SearchFieldType.ExactId || string.IsNullOrEmpty(field.CodeType))
                continue;

            if (field.CodeType == MotherOrgSentinel)
                field.Options = motherOrgOptions ?? new List<FieldOption>();
            else if (field.CodeType == MotherUnitSentinel)
                field.Options = motherUnitOptions ?? new List<FieldOption>();
            else if (field.CodeType.StartsWith(StringFromCodePrefix))
            {
                var inner = field.CodeType.Substring(StringFromCodePrefix.Length);
                field.Options = optionsByStringFromCodeType.TryGetValue(inner, out var stringOpts)
                    ? stringOpts
                    : new List<FieldOption>();
            }
            else if (optionsByCodeType.TryGetValue(field.CodeType, out var opts))
                field.Options = opts;
            // Fields with pre-defined Options (e.g., RecordType, Status, BloodGroup, PresentStatus) already have them set in the registry
        }

        return fields;
    }
}
