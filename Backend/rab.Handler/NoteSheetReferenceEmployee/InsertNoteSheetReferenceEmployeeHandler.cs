using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetReferenceEmployee;

namespace Handler.NoteSheetReferenceEmployee
{
    public class InsertNoteSheetReferenceEmployeeHandler : IRequestHandler<InsertNoteSheetReferenceEmployee, ResultViewModel>
    {
        private readonly INoteSheetReferenceEmployee _repo;
        public InsertNoteSheetReferenceEmployeeHandler(INoteSheetReferenceEmployee repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(InsertNoteSheetReferenceEmployee request, CancellationToken cancellationToken)
        {
            try
            {
                return await _repo.SaveAsync(request.Model);
            }
            catch (Exception) { throw; }
        }
    }
}
