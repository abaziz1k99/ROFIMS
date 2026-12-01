using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.NoteSheetSubject;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetSubject;

public class DeleteNoteSheetSubjectHandler
    : IRequestHandler<DeleteNoteSheetSubjectRequest, ResultViewModel>
{
    private readonly Entity _db;

    public DeleteNoteSheetSubjectHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(DeleteNoteSheetSubjectRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _db.NoteSheetSubject
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet subject not found." };

            entity.IsDeleted = true;
            entity.LastUpdatedBy = string.IsNullOrWhiteSpace(request.LastUpdatedBy) ? "system" : request.LastUpdatedBy;
            entity.Lastupdate = DateTimeOffset.Now;

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel { StatusCode = 200, Description = "Deleted successfully" };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
