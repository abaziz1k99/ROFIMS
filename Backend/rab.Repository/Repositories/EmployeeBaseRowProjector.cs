using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using rab.Models;
using ViewModels;

namespace Repositories;

/// <summary>
/// Projects <see cref="DynamicReportEmployeeBaseView"/> rows into registry-keyed
/// property bags — shared by the dynamic employee-base report and dedicated
/// reports that read from the same view (e.g. Confidential Remarks).
/// </summary>
internal static class EmployeeBaseRowProjector
{
    private static readonly Dictionary<string, PropertyInfo> PropCache =
        typeof(DynamicReportEmployeeBaseView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    public static List<string> ExpandColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = ReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    public static Dictionary<string, object> ProjectRow(
        DynamicReportEmployeeBaseView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"] = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = ReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (PropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && PropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    internal static bool TryGetProperty(string propertyName, out PropertyInfo propertyInfo)
        => PropCache.TryGetValue(propertyName, out propertyInfo);
}
