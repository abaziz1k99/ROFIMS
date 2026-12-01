using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Commands.NoteSheetReferenceEmployee;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetReferenceEmployee
{
    public class UpdateNoteSheetReferenceEmployeeColumnsHandler : IRequestHandler<UpdateNoteSheetReferenceEmployeeColumns, ResultViewModel>
    {
        private readonly Entity _db;
        public UpdateNoteSheetReferenceEmployeeColumnsHandler(Entity db)
        {
            _db = db;
        }

        public async Task<ResultViewModel> Handle(UpdateNoteSheetReferenceEmployeeColumns request, CancellationToken cancellationToken)
        {
            JsonArray columns;
            try
            {
                columns = JsonNode.Parse(request.ColumnsJson ?? "") as JsonArray;
            }
            catch (JsonException)
            {
                columns = null;
            }
            if (columns == null)
                return new ResultViewModel { StatusCode = 400, Description = "ColumnsJson must be a JSON array." };

            var rows = await _db.NoteSheetReferenceEmployee
                .Where(x => x.NoteSheetId == request.NoteSheetId)
                .ToListAsync(cancellationToken);

            var now = DateTimeOffset.UtcNow;
            var updated = 0;
            foreach (var row in rows)
            {
                JsonObject info;
                try
                {
                    info = string.IsNullOrWhiteSpace(row.InformationJson) ? null : JsonNode.Parse(row.InformationJson) as JsonObject;
                }
                catch (JsonException)
                {
                    info = null;
                }
                // A row without a readable snapshot has no columns to restyle — leave it as it is.
                if (info == null) continue;

                info["columns"] = columns.DeepClone();
                row.InformationJson = info.ToJsonString();
                row.LastUpdatedBy = request.UpdatedBy ?? "system";
                row.Lastupdate = now;
                updated++;
            }

            await _db.SaveChangesAsync(cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = $"Columns updated for {updated} member(s)." };
        }
    }
}
