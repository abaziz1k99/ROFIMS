using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.NoteSheetSubject;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetSubject;

public class UpdateNoteSheetSubjectHandler
    : IRequestHandler<UpdateNoteSheetSubjectRequest, ResultViewModel>
{
    private readonly Entity _db;

    public UpdateNoteSheetSubjectHandler(Entity db) => _db = db;

    private static readonly string[] AllowedTypes =
    {
        rab.Model.Enums.NoteSheetType.General,
        rab.Model.Enums.NoteSheetType.NewPosting,
        rab.Model.Enums.NoteSheetType.InterPosting
    };

    public async Task<ResultViewModel> Handle(UpdateNoteSheetSubjectRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _db.NoteSheetSubject
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet subject not found." };

            var type = (request.NoteSheetType ?? string.Empty).Trim();
            if (!AllowedTypes.Contains(type))
                return new ResultViewModel { StatusCode = 400, Description = "Invalid note sheet type." };

            if (string.IsNullOrWhiteSpace(request.SubjectEN) || string.IsNullOrWhiteSpace(request.SubjectBN))
                return new ResultViewModel { StatusCode = 400, Description = "Subject (English) and Subject (Bangla) are required." };

            entity.NoteSheetType = type;
            entity.SubjectEN = request.SubjectEN.Trim();
            entity.SubjectBN = request.SubjectBN.Trim();
            entity.Status = request.Status;
            // Category only applies to General subjects.
            entity.SubjectCategory = rab.Model.Enums.SubjectCategory.Normalize(type, request.SubjectCategory);
            entity.LastUpdatedBy = string.IsNullOrWhiteSpace(request.LastUpdatedBy) ? "system" : request.LastUpdatedBy;
            entity.Lastupdate = DateTimeOffset.Now;

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Updated successfully", Data = entity.Id };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
