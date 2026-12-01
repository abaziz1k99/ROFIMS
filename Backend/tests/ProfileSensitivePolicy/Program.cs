using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using rab.Api.Filters;
using rab.Api.Services;
using System.Security.Claims;
using System.Text.Json.Nodes;

var checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    checks++;
}

var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
Check(!await new ProfileSpecialViewService(null, accessor).CanViewAsync(), "Missing role must deny without accessing the database");
accessor.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Administrator") }));
Check(!await new ProfileSpecialViewService(null, accessor).CanViewAsync(), "Administrator name must not imply Special View");

var records = JsonNode.Parse("""[{"employeeID":1,"isConfidential":false,"additionalRemarks":"public"},{"employeeID":1,"isConfidential":true,"additionalRemarks":"secret"}]""");
ProfileSensitiveDataFilter.Redact(records, true);
Check(records.AsArray().Count == 1 && records[0]["additionalRemarks"].GetValue<string>() == "public", "Public remarks remain; confidential rows are removed");
var wrapped = JsonNode.Parse("""{"data":{"isConfidential":true,"additionalRemarks":"secret"}}""");
ProfileSensitiveDataFilter.Redact(wrapped, true);
Check(wrapped["data"]["additionalRemarks"] == null, "Nested CRUD responses cannot return confidential text");
var service = JsonNode.Parse("""[{"employeeID":1,"remarks":"secret","postingAuth":"retained","rabUnitName":"HQ"}]""");
ProfileSensitiveDataFilter.Redact(service, false);
Check(service[0]["remarks"] == null && service[0]["postingAuth"].GetValue<string>() == "retained", "Only the sensitive service field is redacted");

async Task<(ActionExecutingContext Context, bool Called)> Invoke(string controller, string action, string method, bool allowed)
{
    var http = new DefaultHttpContext();
    http.Request.Method = method;
    var descriptor = new ActionDescriptor { RouteValues = new Dictionary<string, string> { ["controller"] = controller, ["action"] = action } };
    var actionContext = new ActionContext(http, new RouteData(), descriptor, new ModelStateDictionary());
    var filters = new List<IFilterMetadata>();
    var context = new ActionExecutingContext(actionContext, filters, new Dictionary<string, object>(), new object());
    var called = false;
    await new ProfileSensitiveDataFilter(new Grants(allowed), null, null).OnActionExecutionAsync(context, () =>
    {
        called = true;
        return Task.FromResult(new ActionExecutedContext(actionContext, filters, context.Controller));
    });
    return (context, called);
}

foreach (var endpoint in new[] { ("AdditionalRemarksInfo", "GetConfidentialByEmployeeId", "GET"), ("EmployeeInfo", "GetConfidentialRemarksReport", "POST") })
{
    var denied = await Invoke(endpoint.Item1, endpoint.Item2, endpoint.Item3, false);
    Check(!denied.Called && denied.Context.Result is ObjectResult { StatusCode: 403 }, $"{endpoint.Item2} is denied before reading data");
}
foreach (var action in new[] { "SaveAsyn", "UpdateAsyn", "SaveUpdateAsyn", "DeleteAsyn" })
{
    var permitted = await Invoke("RoleMenuPermission", action, "POST", false);
    Check(permitted.Called, $"Signed-in callers can use {action} without a menu grant");
}
var ordinary = await Invoke("OtherController", "GetAll", "GET", false);
Check(ordinary.Called, "Unrelated endpoints retain their behavior");
Console.WriteLine($"Passed {checks} sensitive profile policy checks.");

sealed class Grants(bool allowed) : ProfileSpecialViewService(null, null)
{
    public override Task<bool> CanViewAsync() => Task.FromResult(allowed);
}
