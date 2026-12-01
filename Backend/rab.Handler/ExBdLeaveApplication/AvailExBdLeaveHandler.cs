using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveApplication;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveApplication
{
    public class AvailExBdLeaveHandler : IRequestHandler<AvailExBdLeave, ResultViewModel>
    {
        private readonly IExBdLeaveApplication _appRepo;
        private readonly INoteSheetInfo _nsRepo;
        private readonly IForeignVisitInfo _visitRepo;
        private readonly IForeignVisitFamilyInfo _familyRepo;

        public AvailExBdLeaveHandler(
            IExBdLeaveApplication appRepo,
            INoteSheetInfo nsRepo,
            IForeignVisitInfo visitRepo,
            IForeignVisitFamilyInfo familyRepo)
        {
            _appRepo = appRepo;
            _nsRepo = nsRepo;
            _visitRepo = visitRepo;
            _familyRepo = familyRepo;
        }

        public async Task<ResultViewModel> Handle(AvailExBdLeave request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Load the application
                var apps = await _appRepo.FindByConditionAsync(x => x.ExBdLeaveApplicationId == request.ExBdLeaveApplicationId);
                var app = apps.FirstOrDefault();
                if (app == null)
                    return new ResultViewModel { StatusCode = 404, Description = "Application not found." };

                // 2. Update avail fields
                app.AvailStatus = request.AvailStatus;
                app.AvailStartDate = request.AvailStartDate;
                app.AvailEndDate = request.AvailEndDate;
                if (!string.IsNullOrEmpty(request.Remarks))
                    app.Remarks = request.Remarks;
                app.LastUpdatedBy = request.CurrentUser ?? "system";
                app.Lastupdate = DateTimeOffset.UtcNow;

                var updateResult = await _appRepo.UpdateAsync(app);
                if (updateResult.StatusCode != 200)
                    return updateResult;

                // 3. If Availed, create ForeignVisitInfo + ForeignVisitFamilyInfo
                if (request.AvailStatus == "Availed" && request.AvailStartDate.HasValue && request.AvailEndDate.HasValue)
                {
                    // Get NoteSheet for SubjectId, NoteSheetNo, and files
                    string noteSheetNo = null;
                    int? subjectId = null;
                    string nsFilesReferences = null;
                    if (app.NoteSheetId.HasValue)
                    {
                        var nsList = await _nsRepo.FindByConditionAsync(x => x.NoteSheetId == app.NoteSheetId.Value);
                        var ns = nsList.FirstOrDefault();
                        if (ns != null)
                        {
                            noteSheetNo = ns.NoteSheetNo;
                            subjectId = ns.ExBdLeaveSubjectId;
                            nsFilesReferences = ns.FilesReferences;
                        }
                    }

                    // Parse countries from JSON: can be [12, 45] or [{CountryId:12, CountryName:"..."}]
                    var countryIds = ParseCountryIds(app.DestinationCountriesJson);
                    // Parse family members: can be [101, 102] or [{EmployeeId:..., FMID:101, ...}]
                    var familyIds = ParseFamilyIds(app.FamilyMembersJson);

                    var now = DateTimeOffset.UtcNow;
                    var fromDate = new DateTimeOffset(request.AvailStartDate.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
                    var toDate = new DateTimeOffset(request.AvailEndDate.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);

                    // Merge files from application and notesheet
                    var mergedFiles = MergeFilesReferences(app.FilesReferencesJson, nsFilesReferences);

                    // Create single ForeignVisitInfo with DestinationCountries
                    var visit = new rab.Models.ForeignVisitInfo
                    {
                        EmployeeId = app.ApplicantEmployeeId,
                        ForeignVisitId = 0,
                        SubjectId = subjectId,
                        DestinationCountryId = countryIds.Count > 0 ? countryIds[0] : null,
                        DestinationCountries = app.DestinationCountriesJson,
                        VisitId = app.VisitTypeId,
                        FromDate = fromDate,
                        ToDate = toDate,
                        WithFamily = familyIds.Count > 0,
                        Auth = noteSheetNo,
                        Remarks = app.Remarks,
                        FileName = null,
                        FilesReferences = mergedFiles,
                        CreatedBy = request.CurrentUser ?? "system",
                        CreatedDate = now,
                        LastUpdatedBy = request.CurrentUser ?? "system",
                        Lastupdate = now
                    };

                    var visitResult = await _visitRepo.SaveAsync(visit);
                    int? firstVisitId = null;
                    if (visitResult.StatusCode == 200)
                    {
                        if (visitResult.Data is rab.Models.ForeignVisitInfo saved)
                            firstVisitId = saved.ForeignVisitId;
                        else
                            firstVisitId = visit.ForeignVisitId;
                    }

                    // Create ForeignVisitFamilyInfo entries linked to first visit
                    if (familyIds.Count > 0 && firstVisitId.HasValue && firstVisitId.Value > 0)
                    {
                        foreach (var familyId in familyIds)
                        {
                            var familyEntry = new rab.Models.ForeignVisitFamilyInfo
                            {
                                EmployeeId = app.ApplicantEmployeeId,
                                ForeignVisitFamilyId = 0,
                                ForeignVisitId = firstVisitId.Value,
                                FamilyId = familyId,
                                Remarks = null,
                                CreatedBy = request.CurrentUser ?? "system",
                                CreatedDate = now,
                                LastUpdatedBy = request.CurrentUser ?? "system",
                                Lastupdate = now
                            };
                            await _familyRepo.SaveAsync(familyEntry);
                        }
                    }
                }

                return new ResultViewModel { StatusCode = 200, Description = "Leave avail status updated successfully." };
            }
            catch (Exception ex)
            {
                return new ResultViewModel { StatusCode = 500, Description = ex.Message };
            }
        }

        private static List<int?> ParseCountryIds(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<int?>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                var arr = doc.RootElement;
                if (arr.ValueKind != JsonValueKind.Array) return new List<int?>();

                var result = new List<int?>();
                foreach (var el in arr.EnumerateArray())
                {
                    if (el.ValueKind == JsonValueKind.Number)
                        result.Add(el.GetInt32());
                    else if (el.ValueKind == JsonValueKind.Object)
                    {
                        if (el.TryGetProperty("CountryId", out var cid) || el.TryGetProperty("countryId", out cid))
                            result.Add(cid.GetInt32());
                    }
                }
                return result;
            }
            catch { return new List<int?>(); }
        }

        private static List<int> ParseFamilyIds(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<int>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                var arr = doc.RootElement;
                if (arr.ValueKind != JsonValueKind.Array) return new List<int>();

                var result = new List<int>();
                foreach (var el in arr.EnumerateArray())
                {
                    if (el.ValueKind == JsonValueKind.Number)
                        result.Add(el.GetInt32());
                    else if (el.ValueKind == JsonValueKind.Object)
                    {
                        if (el.TryGetProperty("FMID", out var fmid) || el.TryGetProperty("fmid", out fmid))
                            result.Add(fmid.GetInt32());
                    }
                }
                return result;
            }
            catch { return new List<int>(); }
        }

        /// <summary>Merge file references from application and notesheet into one JSON array.</summary>
        private static string MergeFilesReferences(string appFiles, string nsFiles)
        {
            var merged = new List<JsonElement>();
            AddElements(merged, appFiles);
            AddElements(merged, nsFiles);
            if (merged.Count == 0) return null;
            return JsonSerializer.Serialize(merged);
        }

        private static void AddElements(List<JsonElement> list, string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return;
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in doc.RootElement.EnumerateArray())
                        list.Add(el.Clone());
                }
            }
            catch { }
        }
    }
}
