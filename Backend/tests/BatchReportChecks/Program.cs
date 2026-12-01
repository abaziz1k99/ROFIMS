using System.Reflection;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repositories;
using ViewModels;

// Translate the real report predicate with SQL Server's provider. No database
// connection is opened and no records are read or changed.
using var db = new Entity(new DbContextOptionsBuilder<Entity>()
    .UseSqlServer("Server=localhost;Database=BatchReportChecks;Integrated Security=True;TrustServerCertificate=True")
    .Options);
var repository = new DynamicReportQuery(db);
var applyCriterion = typeof(DynamicReportQuery).GetMethod("ApplyEmployeeBaseCriterion", BindingFlags.NonPublic | BindingFlags.Instance)!;
var field = ReportFieldRegistry.GetField("batch");
var checks = 0;

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checks++;
}

Check(field != null && field.FieldType == ReportFieldType.ExactId && field.CodeType == "Batch",
    "Batch must resolve to the member-entry Batch codes");
Check(!field.DefaultVisible && field.DisplayProperty == null,
    "Batch filtering must not require an extra report-view column");

string Translate(DynamicSearchCriterion criterion)
{
    var scoped = db.VwDynamicReportEmployeeBase.AsNoTracking()
        .Where(member => member.MemberTypeId == 7 && member.PostingStatus == "Servings");
    var filtered = (IQueryable<DynamicReportEmployeeBaseView>)applyCriterion.Invoke(repository, new object[] { scoped, field, criterion })!;
    return filtered.OrderBy(member => member.EmployeeID).Skip(100).Take(100).ToQueryString();
}

foreach (var criterion in new[] {
    new DynamicSearchCriterion { FieldKey = "batch", IdValue = 101 },
    new DynamicSearchCriterion { FieldKey = "batch", IdValues = new() { 101, 202 } },
})
{
    var sql = Translate(criterion);
    Check(sql.Contains("EXISTS") && sql.Contains("[EmployeeInfo]") && sql.Contains("[Batch]"),
        "Batch must filter EmployeeInfo through a correlated EXISTS, without multiplying members");
    Check(sql.Contains("101") && (criterion.IdValues == null || sql.Contains("202")),
        "The predicate must include all bundled batch ids");
    Check(sql.Contains("[MemberTypeId]") && sql.Contains("[PostingStatus]") && sql.Contains("Servings"),
        "Batch filtering must preserve the existing member/status scope");
    Check(sql.Contains("OFFSET") && sql.Contains("FETCH NEXT"),
        "SQL Server must apply batch filtering before pagination");
}

var multiWins = Translate(new DynamicSearchCriterion { FieldKey = "batch", IdValue = 999, IdValues = new() { 101, 202 } });
Check(multiWins.Contains("202") && !multiWins.Contains("999"), "Bundled ids must take precedence over a single id");
Console.WriteLine($"Batch report: {checks} checks passed.");
