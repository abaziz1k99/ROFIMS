using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Commands.EmployeeImport;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.EmployeeImport;

public class ImportEmployeeBulkHandler : IRequestHandler<ImportEmployeeBulk, EmployeeImportResult>
{
    private readonly Entity _db;
    private static readonly Regex IdSuffix = new(@"\[(\d+)\]\s*$", RegexOptions.Compiled);

    public ImportEmployeeBulkHandler(Entity db) => _db = db;

    public async Task<EmployeeImportResult> Handle(ImportEmployeeBulk request, CancellationToken cancellationToken)
    {
        var result = new EmployeeImportResult();

        // Bulk/ETL path: suppress CRUD auditing for the whole import. We do not write one audit row
        // per imported record inside the per-row transactions (performance), and suppression also
        // avoids the audit interceptor's in-transaction audit-save re-entering the open per-row
        // transaction ("A second operation was started on this context instance").
        using var auditOff = AuditSuppressor.Suppress();

        // Lookups + a name->id fallback map (used when a cell holds plain text instead of "Name [id]").
        var lookups = EmployeeImportSchema.BuildLookups(_db);
        var idSets = lookups.ToDictionary(kv => kv.Key, kv => kv.Value.Select(i => i.Id).ToHashSet());
        var nameMaps = lookups.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.GroupBy(i => i.Name.Trim().ToLowerInvariant())
                          .ToDictionary(g => g.Key, g => g.Select(x => x.Id).Distinct().ToList()));

        // Existing (ServiceId|RABID) keys already in the DB.
        var existingKeys = _db.EmployeeInfo.AsNoTracking()
            .Select(e => new { e.ServiceId, e.RABID })
            .ToList()
            .Select(e => DupKey(e.ServiceId, e.RABID))
            .ToHashSet();
        var seenInFile = new HashSet<string>();

        using var stream = new MemoryStream(request.FileContent);
        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheets.FirstOrDefault(s => s.Name == "Data") ?? wb.Worksheet(1);

        // Map header text -> column number (header row = 1).
        var headerRow = ws.Row(1);
        var headerToCol = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var cell in headerRow.CellsUsed())
        {
            var h = cell.GetString().Trim();
            if (h.Length > 0 && !headerToCol.ContainsKey(h)) headerToCol[h] = cell.Address.ColumnNumber;
        }

        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
        var now = DateTimeOffset.UtcNow;
        var by = string.IsNullOrWhiteSpace(request.CreatedBy) ? "import" : request.CreatedBy;

        // The DbContext is configured with EnableRetryOnFailure (SqlServerRetryingExecutionStrategy),
        // which rejects user-initiated transactions unless they run through the execution strategy.
        // Each per-row transaction below is executed as its own retriable unit.
        var strategy = _db.Database.CreateExecutionStrategy();

        for (int r = 2; r <= lastRow; r++)
        {
            _db.ChangeTracker.Clear();
            var row = ws.Row(r);
            string Cell(string header) =>
                headerToCol.TryGetValue(header, out var c) ? row.Cell(c).GetString().Trim() : string.Empty;

            // Skip fully empty rows.
            if (row.CellsUsed().All(c => string.IsNullOrWhiteSpace(c.GetString()))) continue;

            var serviceId = Cell(EmployeeImportSchema.ServiceId);
            var rabId = Cell(EmployeeImportSchema.RABID);
            var nameEn = Cell(EmployeeImportSchema.FullNameEN);

            var rowResult = new EmployeeImportRowResult
            {
                RowNumber = r,
                ServiceId = serviceId,
                RABID = rabId,
                FullNameEN = nameEn
            };
            result.TotalRows++;
            var warnings = new List<string>();

            // Required fields.
            if (string.IsNullOrWhiteSpace(nameEn) || string.IsNullOrWhiteSpace(serviceId))
            {
                rowResult.Status = "Failed";
                rowResult.Message = "Full Name (English) and Service ID are required.";
                result.FailedCount++;
                result.Rows.Add(rowResult);
                continue;
            }

            // Duplicate on Service ID + RAB ID (in-file or already in DB).
            var key = DupKey(serviceId, rabId);
            if (!seenInFile.Add(key) || existingKeys.Contains(key))
            {
                rowResult.Status = "Skipped";
                rowResult.Message = "Duplicate Service ID + RAB ID.";
                result.SkippedCount++;
                result.Rows.Add(rowResult);
                continue;
            }

            // Resolve a "Name [id]" / plain-text cell against a lookup list. When the key
            // cascades and all its parent ids are known, the option is re-resolved against
            // those parents so a stale/pasted value is corrected (or flagged) instead of
            // silently inserted. scopes are the parent ids in CascadeParents order.
            int? Lookup(string header, string lookupKey, params int?[] scopes)
            {
                var raw = Cell(header);
                if (string.IsNullOrWhiteSpace(raw)) return null;
                if (!lookups.TryGetValue(lookupKey, out var items)) return null;

                // Parse the trailing [id] and recover the bare name from the list.
                int? id = null;
                var m = IdSuffix.Match(raw);
                if (m.Success && int.TryParse(m.Groups[1].Value, out var parsed)) id = parsed;
                var name = (id != null ? items.FirstOrDefault(i => i.Id == id)?.Name : null) ?? StripToName(raw);

                // Scoped re-resolution: only when every parent id is known.
                var hasParents = EmployeeImportSchema.CascadeParents.TryGetValue(lookupKey, out var parents);
                if (hasParents && scopes.Length == parents.Length && scopes.All(s => s != null))
                {
                    var owner = scopes.Select(s => s.Value).ToList();
                    var inScope = items.Where(i => i.OwnerIds.SequenceEqual(owner)
                        && string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (inScope.Count == 1) return inScope[0].Id;
                    if (inScope.Count > 1) { warnings.Add($"{header}: '{name}' is ambiguous for the selected parent; left blank."); return null; }
                    if (id != null && items.Any(i => i.Id == id && i.OwnerIds.SequenceEqual(owner))) return id;
                    warnings.Add($"{header}: '{name}' does not belong to the selected parent; left blank.");
                    return null;
                }

                // Unscoped: trust the parsed id, else fall back to a unique name match.
                if (id != null)
                {
                    if (!idSets[lookupKey].Contains(id.Value)) warnings.Add($"{header}: id {id} is not an active option.");
                    return id;
                }
                if (nameMaps[lookupKey].TryGetValue(name.Trim().ToLowerInvariant(), out var ids))
                {
                    if (ids.Count == 1) return ids[0];
                    warnings.Add($"{header}: '{name}' is ambiguous; left blank.");
                    return null;
                }
                warnings.Add($"{header}: '{raw}' not recognized; left blank.");
                return null;
            }

            // Tri-state: Yes / No / Not Applicable. Blank leaves the column NULL
            // ("never set"), which reads as No. Anything unrecognized also lands on
            // NULL but warns, rather than silently being counted as a No.
            RftsStatus? RftsStatusCell(string header)
            {
                var raw = Cell(header);
                if (raw.Length == 0) return null;
                if (raw.Equals("Yes", StringComparison.OrdinalIgnoreCase)) return RftsStatus.Yes;
                if (raw.Equals("No", StringComparison.OrdinalIgnoreCase)) return RftsStatus.No;
                if (raw.Equals("Not Applicable", StringComparison.OrdinalIgnoreCase)
                 || raw.Equals("N/A", StringComparison.OrdinalIgnoreCase)
                 || raw.Equals("NA", StringComparison.OrdinalIgnoreCase)) return RftsStatus.NotApplicable;
                warnings.Add($"{header}: '{raw}' not recognized; left blank.");
                return null;
            }

            DateOnly? Date(string header)
            {
                var c = headerToCol.TryGetValue(header, out var col) ? row.Cell(col) : null;
                if (c == null || c.IsEmpty()) return null;
                if (c.TryGetValue<DateTime>(out var dt)) return DateOnly.FromDateTime(dt);
                var s = c.GetString().Trim();
                if (s.Length == 0) return null;
                foreach (var fmt in new[] { "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "yyyy" })
                    if (DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var p))
                        return DateOnly.FromDateTime(p);
                if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var any))
                    return DateOnly.FromDateTime(any);
                warnings.Add($"{header}: '{s}' is not a valid date; left blank.");
                return null;
            }

            // Resolve parents first so dependent lookups can re-resolve against them.
            var orgId = Lookup(EmployeeImportSchema.MotherOrg, EmployeeImportSchema.LK_MotherOrg);
            var memberTypeId = Lookup(EmployeeImportSchema.MemberType, "EmployeeType");
            var branchId = Lookup(EmployeeImportSchema.Branch, "Corps", orgId);
            var appointmentId = Lookup(EmployeeImportSchema.Appointment, "AppointmentCategory");

            await strategy.ExecuteAsync(async () =>
            {
            using var tx = _db.Database.BeginTransaction();
            try
            {
                var emp = new rab.Models.EmployeeInfo
                {
                    FullNameEN = nameEn,
                    FullNameBN = NullIfEmpty(Cell(EmployeeImportSchema.FullNameBN)),
                    ServiceId = serviceId,
                    RABID = NullIfEmpty(rabId),
                    NID = NullIfEmpty(Cell(EmployeeImportSchema.NID)),
                    OrgId = orgId,
                    LastMotherUnit = Lookup(EmployeeImportSchema.MotherUnit, EmployeeImportSchema.LK_MotherUnit, orgId),
                    MemberType = memberTypeId,
                    OfficerType = Lookup(EmployeeImportSchema.OfficerType, "OfficerType", orgId, memberTypeId),
                    Appointment = appointmentId,
                    Rank = Lookup(EmployeeImportSchema.Rank, "MotherOrgRank", orgId, memberTypeId),
                    Branch = branchId,
                    Trade = Lookup(EmployeeImportSchema.Trade, EmployeeImportSchema.LK_Trade, branchId),
                    Gender = Lookup(EmployeeImportSchema.Gender, "Gender"),
                    MaritalStatus = Lookup(EmployeeImportSchema.MaritalStatus, "MaritalStatus"),
                    Prefix = Lookup(EmployeeImportSchema.Prefix, "Prefix", orgId),
                    Batch = Lookup(EmployeeImportSchema.Batch, "Batch", orgId),
                    JoiningDate = Date(EmployeeImportSchema.JoiningDate),
                    IsRFTSComplted = RftsStatusCell(EmployeeImportSchema.RFTSCompleted),
                    PostingStatus = "Servings",   // bulk entry = presently serving
                    Status = true,
                    IsReliever = false,
                    CreatedBy = by,
                    CreatedDate = now,
                    LastUpdatedBy = by,
                    Lastupdate = now,
                    StatusDate = now
                };
                _db.EmployeeInfo.Add(emp);
                await _db.SaveChangesAsync(cancellationToken);

                // One service row (presently working) when a RAB Unit is given.
                // Resolve the hierarchy top-down so each level re-resolves against its parent.
                var rabUnitId = Lookup(EmployeeImportSchema.RabUnit, EmployeeImportSchema.LK_RabUnit);
                if (rabUnitId != null)
                {
                    var wingId = Lookup(EmployeeImportSchema.RabWing, EmployeeImportSchema.LK_RabWing, rabUnitId);
                    var rbranchId = Lookup(EmployeeImportSchema.RabBranch, EmployeeImportSchema.LK_RabBranch, wingId);
                    var subBranchId = Lookup(EmployeeImportSchema.RabSubBranch, EmployeeImportSchema.LK_RabSubBranch, rbranchId);
                    var sectionId = Lookup(EmployeeImportSchema.RabSection, EmployeeImportSchema.LK_RabSection, subBranchId);
                    var subSectionId = Lookup(EmployeeImportSchema.RabSubSection, EmployeeImportSchema.LK_RabSubSection, sectionId);
                    var svc = new rab.Models.PreviousRABServiceInfo
                    {
                        EmployeeID = emp.EmployeeID,
                        PreviousRABServiceID = 1,
                        RABUnitCodeId = rabUnitId,
                        RABWingCodeId = wingId,
                        RABBranchCodeId = rbranchId,
                        RABSubBranchCodeId = subBranchId,
                        RABSectionCodeId = sectionId,
                        RABSubSectionCodeId = subSectionId,
                        ServiceFrom = Date(EmployeeImportSchema.ServiceFrom),
                        ServiceTo = Date(EmployeeImportSchema.ServiceTo),
                        ServiceFromPrecision = "D",
                        ServiceToPrecision = "D",
                        IsCurrentlyActive = true,                  // bulk entry defaults to currently active
                        Appointment = appointmentId,               // same as the basic-info Appointment
                        PostingAuth = NullIfEmpty(Cell(EmployeeImportSchema.PostingAuth)),
                        Remarks = NullIfEmpty(Cell(EmployeeImportSchema.Remarks)),
                        CreatedBy = by,
                        CreatedDate = now,
                        LastUpdatedBy = by,
                        Lastupdate = now
                    };
                    _db.PreviousRABServiceInfo.Add(svc);
                    await _db.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    warnings.Add("No RAB Unit given; service row not created.");
                }

                await tx.CommitAsync(cancellationToken);
                rowResult.Status = "Inserted";
                rowResult.EmployeeID = emp.EmployeeID;
                rowResult.Message = warnings.Count > 0 ? string.Join(" ", warnings) : string.Empty;
                result.InsertedCount++;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(cancellationToken);
                seenInFile.Remove(key); // wasn't actually inserted
                rowResult.Status = "Failed";
                rowResult.Message = (ex.InnerException?.Message ?? ex.Message);
                result.FailedCount++;
            }
            });
            result.Rows.Add(rowResult);
        }

        return result;
    }

    private static string DupKey(string serviceId, string rabId) =>
        (serviceId ?? string.Empty).Trim().ToLowerInvariant() + "|" + (rabId ?? string.Empty).Trim().ToLowerInvariant();

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    /// <summary>Strips the trailing " [id]" and any " — Parent" qualifier to recover the bare name.</summary>
    private static string StripToName(string raw)
    {
        var s = IdSuffix.Replace(raw, string.Empty).Trim();
        var dash = s.LastIndexOf(" — ", StringComparison.Ordinal);
        if (dash > 0) s = s.Substring(0, dash);
        return s.Trim();
    }
}
