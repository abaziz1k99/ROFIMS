using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetReferenceEmployee;

namespace Handler.NoteSheetReferenceEmployee
{
    public class SyncNoteSheetReferenceEmployeesHandler : IRequestHandler<SyncNoteSheetReferenceEmployees, ResultViewModel>
    {
        private readonly INoteSheetReferenceEmployee _repo;
        public SyncNoteSheetReferenceEmployeesHandler(INoteSheetReferenceEmployee repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SyncNoteSheetReferenceEmployees request, CancellationToken cancellationToken)
        {
            try
            {
                // Get existing reference employees for this notesheet
                var existing = await _repo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
                var existingList = existing.ToList();
                var existingDict = existingList.ToDictionary(e => e.EmployeeId, e => e);

                var newEmployees = request.Employees ?? new List<ReferenceEmployeeItem>();
                var newIds = newEmployees.Select(e => e.EmployeeId).ToHashSet();

                // Delete removed
                foreach (var item in existingList.Where(e => !newIds.Contains(e.EmployeeId)))
                {
                    await _repo.DeleteAsync(x => x.Id == item.Id);
                }

                var now = DateTimeOffset.UtcNow;

                foreach (var emp in newEmployees)
                {
                    if (existingDict.TryGetValue(emp.EmployeeId, out var existingRow))
                    {
                        // Update InformationJson + posted-out id on existing row. A missing posted-out id
                        // keeps the stored one: clients that don't track it (e.g. an older preview edit)
                        // must not wipe the clearance link of an already-verified member.
                        existingRow.InformationJson = emp.InformationJson;
                        existingRow.PostedOutId = emp.PostedOutId ?? existingRow.PostedOutId;
                        existingRow.LastUpdatedBy = request.UpdatedBy ?? "system";
                        existingRow.Lastupdate = now;
                        await _repo.UpdateAsync(existingRow);
                    }
                    else
                    {
                        // Insert new row
                        var model = new rab.Models.NoteSheetReferenceEmployee
                        {
                            NoteSheetId = request.NoteSheetId,
                            EmployeeId = emp.EmployeeId,
                            PostedOutId = emp.PostedOutId,
                            InformationJson = emp.InformationJson,
                            CreatedBy = request.UpdatedBy ?? "system",
                            CreatedDate = now,
                            LastUpdatedBy = request.UpdatedBy ?? "system",
                            Lastupdate = now
                        };
                        await _repo.SaveAsync(model);
                    }
                }

                return new ResultViewModel { StatusCode = 200, Description = "Reference employees synced." };
            }
            catch (Exception) { throw; }
        }
    }
}
