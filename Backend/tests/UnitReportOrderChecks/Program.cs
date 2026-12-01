using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repositories;
using ViewModels;

// Translate the real report ordering with SQL Server's provider, without
// connecting to a database. This catches non-translatable LINQ and ordering
// mistakes that would otherwise only surface on the report's second page.
using var db = new Entity(new DbContextOptionsBuilder<Entity>()
    .UseSqlServer("Server=localhost;Database=UnitReportOrderChecks;Integrated Security=True;TrustServerCertificate=True")
    .Options);
var repository = new DynamicReportQuery(db);
var applyOrder = typeof(DynamicReportQuery).GetMethod("ApplyEmployeeBaseOrder", BindingFlags.NonPublic | BindingFlags.Instance)!;
var checks = 0;

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checks++;
}

string Translate(string reportOrder, string seniority)
{
    var scoped = db.VwDynamicReportEmployeeBase.AsNoTracking()
        .Where(member => member.MemberTypeId == 7 && member.PostingStatus == "Servings");
    var ordered = (IOrderedQueryable<DynamicReportEmployeeBaseView>)applyOrder.Invoke(repository,
        new object[] { scoped, new DynamicReportRequest { ReportOrder = reportOrder, NominalRollSeniority = seniority } })!;
    return ordered.Skip(100).Take(100).ToQueryString();
}

foreach (var unitFirst in new[] { false, true })
foreach (var rankFirst in new[] { false, true })
{
    var sql = Translate(unitFirst ? "UnitSeniority" : "OverallSeniority",
        rankFirst ? "RankSeniority" : "OrganizationSeniority");
    var order = sql[sql.IndexOf("ORDER BY", StringComparison.Ordinal)..];
    var keys = Regex.Matches(order, @"\[(RABUnitId|RabRankId|MotherOrganizationId|ArmyRankId|CorpsId|TradeId|ServiceId|EmployeeID)\]")
        .Select(match => match.Groups[1].Value).ToArray();
    var expected = new List<string>();
    // The first reference resolves the unit's SortOrder; the second keeps
    // units together when two units have the same or a missing SortOrder.
    if (unitFirst) expected.AddRange(new[] { "RABUnitId", "RABUnitId" });
    if (rankFirst) expected.Add("RabRankId");
    expected.AddRange(new[] { "MotherOrganizationId", "ArmyRankId", "CorpsId", "TradeId", "ServiceId", "EmployeeID" });
    Check(keys.SequenceEqual(expected), $"Unexpected order for unit={unitFirst}, rank={rankFirst}: {string.Join(", ", keys)}");
    Check(sql.Contains("WHERE") && sql.Contains("[MemberTypeId] = 7") && sql.Contains("[PostingStatus] = N'Servings'"),
        "Ordering must preserve the existing report scope");
    Check(order.Contains("OFFSET") && order.Contains("FETCH NEXT"), "Ordering must happen before pagination");
    if (unitFirst)
    {
        var unitPrefix = order[..order.IndexOf(rankFirst ? "[RabRankId]" : "[MotherOrganizationId]", StringComparison.Ordinal)];
        Check(Regex.Matches(unitPrefix, "2147483647").Count == 2,
            "Both missing unit sort orders and missing unit ids must sort last");
        Check(unitPrefix.Contains("[SortOrder]") && unitPrefix.Contains("[CommonCode]"),
            "Unit seniority must come from the Org Tree CommonCode SortOrder");
    }
}

var defaultSql = Translate(null, null);
Check(defaultSql == Translate("OverallSeniority", "OrganizationSeniority"), "Omitted options must preserve overall organization seniority");
Check(defaultSql == Translate("unknown", "unknown"), "Unrecognised options must preserve the existing defaults");
Check(Translate("unitseniority", "rankseniority") == Translate("UnitSeniority", "RankSeniority"), "Option values must be case insensitive");
Check(db.Database.GetDbConnection().State == ConnectionState.Closed, "Checks must not open a database connection");
// Exercise the exact ordering methods used by each report, including their
// event-date and child-record tails. No database connection is required.
void CheckReport<T>(string methodName, string[] tail, bool includeCorpsAndTrade = true, bool? relieverJoined = null)
    where T : class
{
    string Query(DynamicReportRequest request)
    {
        var scoped = db.Set<T>().AsNoTracking()
            .Where(v => EF.Property<int?>(v, "MemberTypeId") == 7 && EF.Property<string>(v, "PostingStatus") == "Servings");
        var args = new List<object> { scoped, request };
        if (relieverJoined.HasValue) args.Add(relieverJoined.Value);
        var method = typeof(DynamicReportQuery).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance)!;
        var ordered = (IQueryable<T>)method.Invoke(repository, args.ToArray())!;
        return ordered.Skip(100).Take(100).ToQueryString();
    }

    foreach (var unitFirst in new[] { false, true })
    foreach (var rankFirst in new[] { false, true })
    {
        var sql = Query(new DynamicReportRequest {
            ReportOrder = unitFirst ? "UnitSeniority" : "OverallSeniority",
            NominalRollSeniority = rankFirst ? "RankSeniority" : "OrganizationSeniority",
        });
        var order = sql[sql.IndexOf("\nORDER BY", StringComparison.Ordinal)..];
        var fieldNames = new[] { "RABUnitId", "RabRankId", "MotherOrganizationId", "ArmyRankId", "CorpsId", "TradeId" }.Concat(tail).Distinct();
        var keys = Regex.Matches(order, @"\[(" + string.Join("|", fieldNames) + @")\]")
            .Select(m => m.Groups[1].Value).ToArray();
        var expected = new List<string>();
        if (unitFirst) expected.AddRange(new[] { "RABUnitId", "RABUnitId" });
        if (rankFirst) expected.Add(typeof(T).GetProperty("RabRankId") != null ? "RabRankId" : "ArmyRankId");
        expected.AddRange(new[] { "MotherOrganizationId", "ArmyRankId" });
        if (includeCorpsAndTrade) expected.AddRange(new[] { "CorpsId", "TradeId" });
        expected.AddRange(tail);
        Check(keys.SequenceEqual(expected), $"{methodName}: wrong unit={unitFirst}, rank={rankFirst} order: {string.Join(", ", keys)}");
        Check(sql.Contains("[MemberTypeId] = 7") && sql.Contains("[PostingStatus] = N'Servings'"), $"{methodName}: lost report scope");
        Check(order.Contains("OFFSET") && order.Contains("FETCH NEXT"), $"{methodName}: ordering must precede pagination");
        if (rankFirst && typeof(T).GetProperty("RabRankId") == null)
            Check(order.Contains("[RankEquivalent]") && order.Contains("[EquivalentNameID]") && order.Contains("[SortOrder]"),
                $"{methodName}: must resolve the shared equivalent-rank mapping without new view columns");
        if (tail.Contains("PresentStatusDate")) Check(order.Contains("[PresentStatusDate] DESC"), "Status dates must stay newest first");
        if (tail.Contains("PunishmentDateRAB")) Check(order.Contains("[PunishmentDateRAB] DESC"), "Punishment dates must stay newest first");
        if (tail.Contains("CourseDateFrom")) Check(order.Contains("[CourseDateFrom] DESC"), "Courses must stay newest first within each member");
        if (tail.Contains("PassingYear")) Check(order.Contains("[PassingYear] DESC"), "Education must stay newest first within each member");
    }
    var legacy = Query(new DynamicReportRequest());
    Check(legacy == Query(new DynamicReportRequest { ReportOrder = "unknown", NominalRollSeniority = "unknown" }), $"{methodName}: invalid options must retain defaults");
    Check(legacy == Query(new DynamicReportRequest { ReportOrder = "OverallSeniority", NominalRollSeniority = "OrganizationSeniority" }), $"{methodName}: explicit defaults must match omitted options");
}

CheckReport<DynamicReportNearHomeView>("ApplyNearHomeOrder", new[] { "ServiceId", "EmployeeID" });
CheckReport<DynamicReportNearHomeView>("ApplyRankWiseOrder", new[] { "ServiceId", "EmployeeID" });
CheckReport<DynamicReportJoiningLeaveView>("ApplyJoiningLeaveOrder", new[] { "JoiningLeaveTo", "ServiceId", "RowKey" });
CheckReport<DynamicReportMovementView>("ApplyMovementOrder", new[] { "DateOfRelease", "ServiceId", "RowKey" });
CheckReport<DynamicReportLeaveView>("ApplyLeaveOrder", new[] { "LeaveTo", "ServiceId", "LeaveApplicationId" });
CheckReport<DynamicReportPresentStatusView>("ApplyPresentStatusOrder", new[] { "PresentStatusDate", "ServiceId", "EmployeeID" });
CheckReport<DynamicReportPunishmentView>("ApplyPunishmentOrder", new[] { "PunishmentDateRAB", "ServiceId", "RowKey" });
CheckReport<DynamicReportEmployeeBaseView>("ApplyRftsOrder", new[] { "NameEnglish", "EmployeeID" });
CheckReport<DynamicReportEmployeeCourseView>("ApplyEmployeeCourseOrder", new[] { "ServiceId", "EmployeeID", "CourseDateFrom", "CourseId" }, false);
CheckReport<DynamicReportEmployeeEducationView>("ApplyEmployeeEducationOrder", new[] { "ServiceId", "EmployeeID", "PassingYear", "EducationId" }, false);
CheckReport<DynamicReportFamilyMemberView>("ApplyFamilyOrder", new[] { "ServiceId", "EmployeeID", "RelationId", "FMID" });
CheckReport<DynamicReportEmployeeView>("ApplySort", new[] { "ServiceId", "RowKey" });
CheckReport<DynamicReportLongStayView>("ApplyLongStayOrder", new[] { "JoiningDate", "ServiceId", "EmployeeID" }, relieverJoined: false);
CheckReport<DynamicReportLongStayView>("ApplyLongStayOrder", new[] { "RelieverJoiningDate", "ServiceId", "EmployeeID" }, relieverJoined: true);

var customRequest = new DynamicReportRequest {
    ReportOrder = "UnitSeniority", NominalRollSeniority = "RankSeniority",
    Sort = new() { new DynamicReportSort { FieldKey = "serviceId", Direction = "desc" } },
};
var customQuery = (IQueryable<DynamicReportEmployeeView>)typeof(DynamicReportQuery)
    .GetMethod("ApplySort", BindingFlags.NonPublic | BindingFlags.Instance)!
    .Invoke(repository, new object[] { db.VwDynamicReportEmployee.AsNoTracking(), customRequest })!;
var customSql = customQuery.Skip(10).Take(10).ToQueryString();
var customOrder = customSql[customSql.IndexOf("\nORDER BY", StringComparison.Ordinal)..];
Check(customOrder.Contains("[ServiceId] DESC") && customOrder.Contains("[RowKey]"), "Explicit custom sorting must retain its direction and stable row key");
Check(!customOrder.Contains("[RABUnitId]") && !customOrder.Contains("[RankEquivalent]"), "Explicit custom sort must take precedence over seniority");

// Unit Duration orders deduplicated member keys in memory. Exercise the actual
// sorter with tied units, missing sort orders/ranks/units and identical Service IDs.
var keyType = typeof(DynamicReportQuery).GetNestedType("UnitDurationMemberSortKey", BindingFlags.NonPublic)!;
var fixtures = new (int id, int? unit, int org, int rank, int? equivalent, string service)[] {
    (1, 100, 10, 110, 2000, "A"), (2, 200, 20, 210, 1000, "B"),
    (3, 100, 20, 210, 1000, "C"), (4, 200, 10, 110, 2000, "D"),
    (5, 300, 10, 110, 1000, "E"), (6, 400, 10, 110, 1000, "F"),
    (7, null, 10, 110, null, "G"), (8, 100, 10, 110, 2000, "A"),
};
var members = Array.CreateInstance(keyType, fixtures.Length);
for (var i = 0; i < fixtures.Length; i++)
{
    var f = fixtures[i];
    var row = Activator.CreateInstance(keyType, nonPublic: true)!;
    foreach (var (key, value) in new (string, object)[] {
        ("EmployeeID", f.id), ("UnitId", f.unit), ("OrgId", f.org), ("RankId", f.rank),
        ("RabRankId", f.equivalent), ("ServiceId", f.service),
    }) keyType.GetProperty(key)!.SetValue(row, value);
    members.SetValue(row, i);
}
var orgSort = new Dictionary<int, int> { [10] = 1, [20] = 2 };
var codeSort = new Dictionary<int, int> { [100] = 2, [200] = 1, [300] = 1, [110] = 1, [210] = 1, [1000] = 1, [2000] = 2 };
var memoryCases = new[] {
    (unit: false, rank: false, ids: new[] { 1, 8, 4, 5, 6, 7, 2, 3 }),
    (unit: false, rank: true, ids: new[] { 5, 6, 2, 3, 1, 8, 4, 7 }),
    (unit: true, rank: false, ids: new[] { 4, 2, 5, 1, 8, 3, 6, 7 }),
    (unit: true, rank: true, ids: new[] { 2, 4, 5, 3, 1, 8, 6, 7 }),
};
foreach (var c in memoryCases)
{
    var result = (System.Collections.IEnumerable)typeof(DynamicReportQuery)
        .GetMethod("OrderUnitDurationMembers", BindingFlags.NonPublic | BindingFlags.Static)!
        .Invoke(null, new object[] { members, new DynamicReportRequest {
            ReportOrder = c.unit ? "UnitSeniority" : "OverallSeniority",
            NominalRollSeniority = c.rank ? "RankSeniority" : "OrganizationSeniority",
        }, orgSort, codeSort })!;
    var ids = result.Cast<object>().Select(row => (int)keyType.GetProperty("EmployeeID")!.GetValue(row)!).ToArray();
    Check(ids.SequenceEqual(c.ids), $"Unit Duration: wrong unit={c.unit}, rank={c.rank} order");
    Check(ids.Skip(2).Take(3).SequenceEqual(c.ids.Skip(2).Take(3)), "Unit Duration must apply pagination after ordering");
    Check(ids.Distinct().Count() == fixtures.Length, "Unit Duration must preserve every deduplicated member");
}
Check(db.Database.GetDbConnection().State == ConnectionState.Closed, "All SQL checks must remain offline");
Console.WriteLine($"Report sorting: {checks} checks passed.");
