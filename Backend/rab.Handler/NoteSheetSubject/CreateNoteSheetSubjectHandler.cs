using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.NoteSheetSubject;
using MediatR;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetSubject;

public class CreateNoteSheetSubjectHandler
    : IRequestHandler<CreateNoteSheetSubjectRequest, ResultViewModel>
{
    private readonly Entity _db;

    public CreateNoteSheetSubjectHandler(Entity db) => _db = db;

    // Only these three note-sheet types are managed here; Ex-BD Leave uses CommonCode 'SubjectType'.
    private static readonly string[] AllowedTypes =
    {
        rab.Model.Enums.NoteSheetType.General,
        rab.Model.Enums.NoteSheetType.NewPosting,
        rab.Model.Enums.NoteSheetType.InterPosting
    };

    public async Task<ResultViewModel> Handle(CreateNoteSheetSubjectRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var type = (request.NoteSheetType ?? string.Empty).Trim();
            if (!AllowedTypes.Contains(type))
                return new ResultViewModel { StatusCode = 400, Description = "Invalid note sheet type." };

            if (string.IsNullOrWhiteSpace(request.SubjectEN) || string.IsNullOrWhiteSpace(request.SubjectBN))
                return new ResultViewModel { StatusCode = 400, Description = "Subject (English) and Subject (Bangla) are required." };

            var entity = new rab.Models.NoteSheetSubject
            {
                NoteSheetType = type,
                SubjectEN = request.SubjectEN.Trim(),
                SubjectBN = request.SubjectBN.Trim(),
                Status = request.Status,
                // Category only applies to General subjects.
                SubjectCategory = rab.Model.Enums.SubjectCategory.Normalize(type, request.SubjectCategory),
                IsDeleted = false,
                CreatedBy = string.IsNullOrWhiteSpace(request.CreatedBy) ? "system" : request.CreatedBy,
                CreatedDate = DateTimeOffset.Now
            };

            _db.NoteSheetSubject.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Saved successfully", Data = entity.Id };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
