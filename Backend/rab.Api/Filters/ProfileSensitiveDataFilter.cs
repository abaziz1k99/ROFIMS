using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Queries.EmployeeInfo;
using rab.Api.Services;
using rab.Api.Extensions;
using rab.Models;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace rab.Api.Filters;

/// <summary>Enforces sensitive read access, including legacy GETs and CRUD response payloads.</summary>
public class ProfileSensitiveDataFilter(
    ProfileSpecialViewService permissions, Entity db, IMediator mediator) : IAsyncActionFilter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var controller = context.ActionDescriptor.RouteValues["controller"];
        var action = context.ActionDescriptor.RouteValues["action"] ?? "";
        var isWrite = !HttpMethods.IsGet(context.HttpContext.Request.Method)
            && !action.StartsWith("Get", StringComparison.OrdinalIgnoreCase);

        var remarks = controller == "AdditionalRemarksInfo";
        var service = controller == "PreviousRABServiceInfo";
        var confidentialReport = controller == "EmployeeInfo" && action == "GetConfidentialRemarksReport";
        if (!remarks && !service && !confidentialReport)
        {
            await next();
            return;
        }

        var allowed = await permissions.CanViewAsync();
        if ((!allowed && confidentialReport) || (!allowed && remarks && action == "GetConfidentialByEmployeeId"))
        {
            context.Result = Denied();
            return;
        }

        // Reuse the same employee scope gate as the main profile before detail reads/writes.
        var employeeId = context.ActionArguments.Values.OfType<PreviousRABServiceInfo>().FirstOrDefault()?.EmployeeID
            ?? context.ActionArguments.Values.OfType<AdditionalRemarksInfo>().FirstOrDefault()?.EmployeeID;
        employeeId ??= context.ActionArguments.Where(p => p.Key.Equals("EmployeeID", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Value as int?).FirstOrDefault();
        if (remarks)
        {
            var remarkId = context.ActionArguments.Values.OfType<AdditionalRemarksInfo>().FirstOrDefault()?.AdditionalRemarksId
                ?? context.ActionArguments.Where(p => p.Key.Equals("AdditionalRemarksId", StringComparison.OrdinalIgnoreCase))
                    .Select(p => p.Value as int?).FirstOrDefault();
            if (remarkId is > 0)
            {
                var storedEmployeeId = await db.AdditionalRemarksInfo.AsNoTracking()
                    .Where(r => r.AdditionalRemarksId == remarkId).Select(r => (int?)r.EmployeeID).FirstOrDefaultAsync();
                if (employeeId is > 0 && storedEmployeeId.HasValue && employeeId != storedEmployeeId)
                {
                    context.Result = Denied();
                    return;
                }
                employeeId ??= storedEmployeeId;
            }
        }
        if (employeeId is > 0)
        {
            var userId = context.HttpContext.User.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)
                || await mediator.Send(new GetEmployeePersonalServiceOverview(employeeId.Value, userId)) == null)
            {
                context.Result = new NotFoundResult();
                return;
            }
        }

        if (!allowed && isWrite)
        {
            if (remarks)
            {
                var model = context.ActionArguments.Values.OfType<AdditionalRemarksInfo>().FirstOrDefault();
                var id = model?.AdditionalRemarksId
                    ?? context.ActionArguments.Values.OfType<int>().FirstOrDefault();
                if (model?.IsConfidential == true || await db.AdditionalRemarksInfo.AsNoTracking()
                    .AnyAsync(r => r.AdditionalRemarksId == id && r.IsConfidential))
                {
                    context.Result = Denied();
                    return;
                }
            }
            if (service)
            {
                var model = context.ActionArguments.Values.OfType<PreviousRABServiceInfo>().FirstOrDefault();
                if (model != null)
                {
                    // A redacted editor payload must never erase or replace the stored value.
                    model.Remarks = await db.PreviousRABServiceInfo.AsNoTracking()
                        .Where(r => r.PreviousRABServiceID == model.PreviousRABServiceID && r.EmployeeID == model.EmployeeID)
                        .Select(r => r.Remarks).FirstOrDefaultAsync();
                }
            }
        }

        var executed = await next();
        // Unscoped legacy GetAll endpoints are not a second route to sensitive values.
        // Authorized clients use the employee-specific endpoints, which run the scope gate above.
        if ((!allowed || employeeId == null) && !confidentialReport
            && executed.Result is ObjectResult result && result.Value != null)
        {
            // Project to a response document; never redact tracked EF entities in-place.
            var document = JsonSerializer.SerializeToNode(result.Value, JsonOptions);
            Redact(document, remarks);
            result.Value = document;
            result.DeclaredType = null;
        }
    }

    public static void Redact(JsonNode node, bool confidentialRecords)
    {
        if (node is JsonArray array)
        {
            for (var i = array.Count - 1; i >= 0; i--)
            {
                if (confidentialRecords && array[i] is JsonObject item && item["isConfidential"]?.GetValue<bool>() == true)
                    array.RemoveAt(i);
                else Redact(array[i], confidentialRecords);
            }
        }
        else if (node is JsonObject obj)
        {
            if (confidentialRecords && obj["isConfidential"]?.GetValue<bool>() == true)
                obj["additionalRemarks"] = null;
            if (!confidentialRecords && obj.ContainsKey("remarks")) obj["remarks"] = null;
            foreach (var property in obj.ToList()) Redact(property.Value, confidentialRecords);
        }
    }

    private static ObjectResult Denied() => new(new { message = "You do not have permission to view or change this information." })
    { StatusCode = StatusCodes.Status403Forbidden };
}
