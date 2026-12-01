using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using MediatR;
using Queries.EmployeeImport;
using rab.Models;

namespace Handler.EmployeeImport;

public class BuildEmployeeImportTemplateHandler : IRequestHandler<BuildEmployeeImportTemplate, byte[]>
{
    private readonly Entity _db;
    private const int MaxDataRows = 1000;

    public BuildEmployeeImportTemplateHandler(Entity db) => _db = db;

    public Task<byte[]> Handle(BuildEmployeeImportTemplate request, CancellationToken cancellationToken)
    {
        var lookups = EmployeeImportSchema.BuildLookups(_db);
        var columns = EmployeeImportSchema.Columns;
        var cascade = EmployeeImportSchema.CascadeParents;

        using var wb = new XLWorkbook();
        var data = wb.Worksheets.Add("Data");
        var look = wb.Worksheets.Add("Lookups");

        // Header text -> Data-sheet column letter, used by cascading INDIRECT formulas.
        string ColLetter(string header)
        {
            var idx = columns.ToList().FindIndex(c => c.Header == header);
            return XLHelper.GetColumnLetterFromNumber(idx + 1);
        }

        int lookCol = 1; // next free column on the Lookups sheet

        // 1a) Flat (non-cascading) lookups: one column each, remembered as an A1 range.
        var flatRanges = new Dictionary<string, string>();
        foreach (var key in columns.Where(c => c.Kind == ColKind.Lookup && !cascade.ContainsKey(c.LookupKey))
                                    .Select(c => c.LookupKey).Distinct())
        {
            var items = lookups.TryGetValue(key, out var list) ? list : new List<EmployeeImportSchema.LookupItem>();
            look.Cell(1, lookCol).Value = key;
            look.Cell(1, lookCol).Style.Font.Bold = true;
            for (int i = 0; i < items.Count; i++)
                look.Cell(i + 2, lookCol).Value = items[i].Label;

            var letter = XLHelper.GetColumnLetterFromNumber(lookCol);
            int last = items.Count + 1;
            flatRanges[key] = $"Lookups!${letter}$2:${letter}${(last < 2 ? 2 : last)}";
            lookCol++;
        }

        // 1b) Cascading lookups: one column per key. Options are grouped by their parent
        //     id-tuple; each group gets a named range "L_<key>_<id1>_<id2>..." that the
        //     child column references via INDIRECT built from the parent cells.
        var cascadeKeys = new HashSet<string>();
        foreach (var key in columns.Where(c => c.Kind == ColKind.Lookup && cascade.ContainsKey(c.LookupKey))
                                    .Select(c => c.LookupKey).Distinct())
        {
            cascadeKeys.Add(key);
            var items = lookups.TryGetValue(key, out var list) ? list : new List<EmployeeImportSchema.LookupItem>();
            var letter = XLHelper.GetColumnLetterFromNumber(lookCol);
            look.Cell(1, lookCol).Value = key;
            look.Cell(1, lookCol).Style.Font.Bold = true;

            int writeRow = 2;
            foreach (var grp in items.Where(i => i.OwnerIds.Count > 0)
                                     .GroupBy(i => string.Join("_", i.OwnerIds)))
            {
                int start = writeRow;
                foreach (var it in grp)
                    look.Cell(writeRow++, lookCol).Value = it.Label;
                int end = writeRow - 1;
                if (end >= start)
                    wb.NamedRanges.Add($"L_{key}_{grp.Key}", $"Lookups!${letter}${start}:${letter}${end}");
                writeRow++; // blank spacer between parent blocks
            }
            lookCol++;
        }

        look.Hide();

        // 2) Header row on the Data sheet.
        for (int i = 0; i < columns.Count; i++)
        {
            var cell = data.Cell(1, i + 1);
            cell.Value = columns[i].Header;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            var note = columns[i].Note;
            if (!string.IsNullOrEmpty(note))
                cell.CreateComment().AddText(note);
        }
        data.SheetView.FreezeRows(1);

        // 3) Per-column formatting + data validation over the data rows.
        for (int i = 0; i < columns.Count; i++)
        {
            var col = columns[i];
            var range = data.Range(2, i + 1, MaxDataRows, i + 1);
            switch (col.Kind)
            {
                case ColKind.Date:
                    range.Style.NumberFormat.Format = "dd-mm-yyyy";
                    range.Style.DateFormat.Format = "dd-mm-yyyy";
                    break;
                case ColKind.RftsStatus:
                    range.SetDataValidation().List("\"Yes,No,Not Applicable\"", true);
                    break;
                case ColKind.Fixed:
                    range.SetDataValidation().List("\"" + string.Join(",", col.FixedValues) + "\"", true);
                    break;
                case ColKind.Lookup when cascadeKeys.Contains(col.LookupKey):
                    {
                        // Child list = INDIRECT("L_<key>_" & id(parent1) & "_" & id(parent2) ...).
                        // id(cell) extracts the number between [ ] in the parent cell.
                        static string IdOf(string cell) =>
                            $"MID({cell},FIND(\"[\",{cell})+1,FIND(\"]\",{cell})-FIND(\"[\",{cell})-1)";
                        var parts = cascade[col.LookupKey]
                            .Select(h => IdOf($"${ColLetter(h)}2")); // abs col, relative row (anchor row 2)
                        var formula = $"INDIRECT(\"L_{col.LookupKey}_\"&{string.Join("&\"_\"&", parts)})";
                        var dv = range.SetDataValidation();
                        dv.List(formula, true);
                        dv.IgnoreBlanks = true;
                        break;
                    }
                case ColKind.Lookup:
                    if (flatRanges.TryGetValue(col.LookupKey, out var r))
                        range.SetDataValidation().List(r, true);
                    break;
            }
        }

        data.Columns().AdjustToContents();
        foreach (var c in data.Columns())
            if (c.Width > 40) c.Width = 40;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return Task.FromResult(ms.ToArray());
    }
}
